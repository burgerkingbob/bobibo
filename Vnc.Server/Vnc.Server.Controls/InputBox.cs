#nullable disable

using System.Drawing;
using System.Windows.Forms;

namespace Vnc.Server.Controls;

public class InputBox
{
	public static DialogResult ShowInputDialog(string name, ref string input)
	{
		Size clientSize = new Size(200, 70);
		Form form = new Form
		{
			StartPosition = FormStartPosition.CenterParent,
			FormBorderStyle = FormBorderStyle.FixedDialog,
			ClientSize = clientSize,
			Text = name
		};
		TextBox textBox = new TextBox
		{
			Size = new Size(clientSize.Width - 10, 23),
			Location = new Point(5, 5),
			Text = input
		};
		form.Controls.Add(textBox);
		Button button = new Button
		{
			DialogResult = DialogResult.OK,
			Name = "okButton",
			Size = new Size(75, 23),
			Text = "Kill",
			Location = new Point(clientSize.Width - 80 - 80, 39)
		};
		form.Controls.Add(button);
		Button button2 = new Button
		{
			DialogResult = DialogResult.Cancel,
			Name = "cancelButton",
			Size = new Size(75, 23),
			Text = "Cancel",
			Location = new Point(clientSize.Width - 80, 39)
		};
		form.Controls.Add(button2);
		form.AcceptButton = button;
		form.CancelButton = button2;
		DialogResult result = form.ShowDialog();
		input = textBox.Text;
		return result;
	}
}
