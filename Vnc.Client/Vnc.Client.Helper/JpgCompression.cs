#nullable disable

using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

namespace Vnc.Client.Helper;

public class JpgCompression : IDisposable
{
	public readonly ImageCodecInfo _encoderInfo;

	public readonly EncoderParameters _encoderParams;

	public IntPtr encoderParamsMemory = IntPtr.Zero;

	public Guid g;

	public JpgCompression(long quality)
	{
		EncoderParameter encoderParameter = new EncoderParameter(Encoder.Quality, quality);
		_encoderInfo = GetEncoderInfo("image/jpeg");
		_encoderParams = new EncoderParameters(2);
		_encoderParams.Param[0] = encoderParameter;
		_encoderParams.Param[1] = new EncoderParameter(Encoder.Compression, 13L);
		encoderParamsMemory = ConvertToMemory(_encoderParams);
		g = _encoderInfo.Clsid;
	}

	private IntPtr ConvertToMemory(EncoderParameters encoder)
	{
		int num = Marshal.SizeOf(typeof(EncoderParameter));
		int num2 = encoder.Param.Length;
		IntPtr intPtr;
		long num3;
		checked
		{
			intPtr = Marshal.AllocHGlobal(num2 * num + Marshal.SizeOf(typeof(IntPtr)));
			if (intPtr == IntPtr.Zero)
			{
				throw new Exception("out of memory");
			}
			Marshal.WriteIntPtr(intPtr, (IntPtr)num2);
			num3 = (long)intPtr + Marshal.SizeOf(typeof(IntPtr));
		}
		for (int i = 0; i < num2; i++)
		{
			Marshal.StructureToPtr(encoder.Param[i], (IntPtr)(num3 + i * num), fDeleteOld: false);
		}
		return intPtr;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing && _encoderParams != null)
		{
			_encoderParams.Dispose();
		}
	}

	public byte[] Compress(Bitmap bmp)
	{
		using MemoryStream memoryStream = new MemoryStream();
		bmp.Save(memoryStream, _encoderInfo, _encoderParams);
		return memoryStream.ToArray();
	}

	public void Compress(Bitmap bmp, ref Stream targetStream)
	{
		bmp.Save(targetStream, _encoderInfo, _encoderParams);
	}

	private ImageCodecInfo GetEncoderInfo(string mimeType)
	{
		ImageCodecInfo[] imageEncoders = ImageCodecInfo.GetImageEncoders();
		int num = imageEncoders.Length - 1;
		for (int i = 0; i <= num; i++)
		{
			if (imageEncoders[i].MimeType == mimeType)
			{
				return imageEncoders[i];
			}
		}
		return null;
	}
}
