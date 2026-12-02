using System.Collections;
using System.Reflection;

namespace Vnc.Common.BinaryConverter;

public static class BinaryConverter
{
    private static readonly Dictionary<int, Type> RegisteredTypes = new();

    private static readonly HashSet<Type> BuiltInTypes = new()
    {
        typeof(int),
        typeof(uint),
        typeof(long),
        typeof(ulong),
        typeof(float),
        typeof(double),
        typeof(string),
        typeof(bool),
        typeof(byte[])
    };

    public static byte[] SerializeObject<T>(T obj)
    {
        Type type = typeof(T);
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write(MessageTypeId.FromName(type.Name));
        WriteType(writer, type, obj);
        return stream.ToArray();
    }

    public static object DeserializeObject(byte[] bytes)
    {
        using var stream = new MemoryStream(bytes);
        using var reader = new BinaryReader(stream);
        int typeId = reader.ReadInt32();
        if (!RegisteredTypes.TryGetValue(typeId, out Type? type))
        {
            throw new InvalidDataException($"Unknown message type ID: {typeId}.");
        }

        object instance = Activator.CreateInstance(type)!;
        ReadType(reader, type, instance);
        return instance;
    }

    public static void RegisterTypes(Type interfaceType)
    {
        IEnumerable<Type> messageTypes = interfaceType.Assembly
            .GetTypes()
            .Where(type => interfaceType.IsAssignableFrom(type) && !type.IsInterface && !type.IsAbstract);

        foreach (Type type in messageTypes)
        {
            RegisteredTypes[MessageTypeId.FromName(type.Name)] = type;
        }
    }

    private static void WriteType(BinaryWriter writer, Type type, object? instance)
    {
        foreach (PropertyInfo property in type.GetProperties())
        {
            object? value = property.GetValue(instance);
            if (BuiltInTypes.Contains(property.PropertyType))
            {
                writer.WriteValue(property.PropertyType, value!);
            }
            else if (typeof(IList).IsAssignableFrom(property.PropertyType))
            {
                var list = (IList)value!;
                writer.Write(list.Count);
                Type elementType = property.PropertyType.GetElementType()!;
                foreach (object? item in list)
                {
                    WriteType(writer, elementType, item);
                }
            }
            else
            {
                WriteType(writer, property.PropertyType, value);
            }
        }
    }

    private static void ReadType(BinaryReader reader, Type type, object instance)
    {
        foreach (PropertyInfo property in type.GetProperties())
        {
            if (BuiltInTypes.Contains(property.PropertyType))
            {
                property.SetValue(instance, reader.ReadValue(property.PropertyType));
            }
            else if (typeof(IList).IsAssignableFrom(property.PropertyType))
            {
                int count = reader.ReadInt32();
                var list = (IList)Activator.CreateInstance(property.PropertyType, count)!;
                Type elementType = property.PropertyType.GetElementType()!;
                for (int index = 0; index < count; index++)
                {
                    object item = Activator.CreateInstance(elementType)!;
                    ReadType(reader, elementType, item);
                    list[index] = item;
                }

                property.SetValue(instance, list);
            }
            else
            {
                object value = Activator.CreateInstance(property.PropertyType)!;
                ReadType(reader, property.PropertyType, value);
                property.SetValue(instance, value);
            }
        }
    }

    private static void WriteValue(this BinaryWriter writer, Type type, object value)
    {
        if (type == typeof(string)) writer.Write((string)value);
        else if (type == typeof(byte[]))
        {
            var bytes = (byte[])value;
            writer.Write(bytes.Length);
            writer.Write(bytes);
        }
        else if (type == typeof(int)) writer.Write((int)value);
        else if (type == typeof(uint)) writer.Write((uint)value);
        else if (type == typeof(long)) writer.Write((long)value);
        else if (type == typeof(ulong)) writer.Write((ulong)value);
        else if (type == typeof(double)) writer.Write((double)value);
        else if (type == typeof(bool)) writer.Write((bool)value);
        else if (type == typeof(float)) writer.Write((float)value);
        else throw new NotSupportedException($"Unsupported property type: {type.FullName}.");
    }

    private static object ReadValue(this BinaryReader reader, Type type)
    {
        if (type == typeof(string)) return reader.ReadString();
        if (type == typeof(byte[])) return reader.ReadBytes(reader.ReadInt32());
        if (type == typeof(int)) return reader.ReadInt32();
        if (type == typeof(uint)) return reader.ReadUInt32();
        if (type == typeof(long)) return reader.ReadInt64();
        if (type == typeof(ulong)) return reader.ReadUInt64();
        if (type == typeof(double)) return reader.ReadDouble();
        if (type == typeof(bool)) return reader.ReadBoolean();
        if (type == typeof(float)) return reader.ReadSingle();
        throw new NotSupportedException($"Unsupported property type: {type.FullName}.");
    }
}
