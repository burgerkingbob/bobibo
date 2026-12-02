#nullable disable

using System;
using System.ComponentModel;
using System.Drawing;
using System.Net;
using System.Net.NetworkInformation;
using System.Windows.Forms;
using RJCodeAdvance.RJControls;
using Vnc.Server.Connection;
using Vnc.Server.Handlers;
using Vnc.Server.ReverseProxy;

namespace Vnc.Server.Forms;

public class FrmSocksDialog : Form
{
	private readonly Client _client;

	private readonly IServerEvents _events;

	private readonly IContainer components = new Container();

	private Label LblPort;

	private RJTextBox PortText;

	private RJButton StartBtn;

	public FrmSocksDialog(Client client, IServerEvents events)
	{
		InitializeComponent();
		_client = client;
		_events = events;
		Text = $"{_client.Username} - Socks Server";
	}

	private void StartBtn_Click(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(PortText.Texts))
		{
			MessageBox.Show("Enter Port");
			return;
		}
		if (!int.TryParse(PortText.Texts, out var result))
		{
			MessageBox.Show("Enter a vaild port");
			return;
		}
		if (result < 1 || result > 65535)
		{
			MessageBox.Show("port must be between 1 and 65535");
			return;
		}
		if (!IsPortAvailable(result))
		{
			MessageBox.Show("port already being used");
			return;
		}
		if (_client.SocksServer == null || _client.SocksServer.IsDisposed)
		{
			_client.SocksServer = new SocksServer(result, _client);
			_ = _client.SocksServer.StartListening();
			MessageBox.Show("Socks Started !");
			_events.AddSocksToListView(_client.SocksServer);
		}
		else
		{
			MessageBox.Show($"There is a Socks with Port {_client.SocksServer.Port} already opened for this client");
			_events.SelectSocksItemBySocksServer(_client.SocksServer);
		}
		Close();
	}

	private static bool IsPortAvailable(int port)
	{
		IPEndPoint[] activeTcpListeners = IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners();
		for (int i = 0; i < activeTcpListeners.Length; i++)
		{
			if (activeTcpListeners[i].Port == port)
			{
				return false;
			}
		}
		return true;
	}

	private void FrmSocksDialog_Load(object sender, EventArgs e)
	{
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.LblPort = new System.Windows.Forms.Label();
		this.PortText = new RJTextBox();
		this.StartBtn = new RJButton();
		base.SuspendLayout();
		this.LblPort.AutoSize = true;
		this.LblPort.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LblPort.ForeColor = System.Drawing.Color.White;
		this.LblPort.Location = new System.Drawing.Point(12, 34);
		this.LblPort.Name = "LblPort";
		this.LblPort.Size = new System.Drawing.Size(94, 20);
		this.LblPort.TabIndex = 0;
		this.LblPort.Text = "Socks Port :";
		((System.Windows.Forms.Control)(object)this.PortText).BackColor = System.Drawing.Color.FromArgb(11, 7, 17);
		this.PortText.BorderColor = System.Drawing.Color.FromArgb(11, 7, 17);
		this.PortText.BorderFocusColor = System.Drawing.Color.FromArgb(11, 7, 17);
		this.PortText.BorderRadius = 10;
		this.PortText.BorderSize = 1;
		((System.Windows.Forms.Control)(object)this.PortText).Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		((System.Windows.Forms.Control)(object)this.PortText).ForeColor = System.Drawing.Color.FromArgb(235, 42, 83);
		((System.Windows.Forms.Control)(object)this.PortText).Location = new System.Drawing.Point(113, 34);
		((System.Windows.Forms.Control)(object)this.PortText).Margin = new System.Windows.Forms.Padding(4);
		this.PortText.Multiline = false;
		((System.Windows.Forms.Control)(object)this.PortText).Name = "PortText";
		((System.Windows.Forms.Control)(object)this.PortText).Padding = new System.Windows.Forms.Padding(7, 5, 7, 5);
		this.PortText.PasswordChar = false;
		this.PortText.PlaceholderColor = System.Drawing.Color.DarkGray;
		this.PortText.PlaceholderText = "Port Number";
		((System.Windows.Forms.Control)(object)this.PortText).Size = new System.Drawing.Size(213, 27);
		((System.Windows.Forms.Control)(object)this.PortText).TabIndex = 22;
		this.PortText.Texts = "";
		this.PortText.UnderlinedStyle = false;
		((System.Windows.Forms.Control)(object)this.StartBtn).BackColor = System.Drawing.Color.FromArgb(235, 42, 83);
		this.StartBtn.BackgroundColor = System.Drawing.Color.FromArgb(235, 42, 83);
		this.StartBtn.BorderColor = System.Drawing.Color.Pink;
		this.StartBtn.BorderRadius = 15;
		this.StartBtn.BorderSize = 0;
		((System.Windows.Forms.ButtonBase)(object)this.StartBtn).FlatAppearance.BorderSize = 0;
		((System.Windows.Forms.ButtonBase)(object)this.StartBtn).FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		((System.Windows.Forms.Control)(object)this.StartBtn).Font = new System.Drawing.Font("Impact", 14f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		((System.Windows.Forms.Control)(object)this.StartBtn).ForeColor = System.Drawing.Color.White;
		((System.Windows.Forms.Control)(object)this.StartBtn).Location = new System.Drawing.Point(113, 67);
		((System.Windows.Forms.Control)(object)this.StartBtn).Margin = new System.Windows.Forms.Padding(2);
		((System.Windows.Forms.Control)(object)this.StartBtn).Name = "StartBtn";
		((System.Windows.Forms.Control)(object)this.StartBtn).Size = new System.Drawing.Size(213, 32);
		((System.Windows.Forms.Control)(object)this.StartBtn).TabIndex = 21;
		((System.Windows.Forms.Control)(object)this.StartBtn).Text = "Start Socks Proxy";
		this.StartBtn.TextColor = System.Drawing.Color.White;
		((System.Windows.Forms.ButtonBase)(object)this.StartBtn).UseVisualStyleBackColor = false;
		((System.Windows.Forms.Control)(object)this.StartBtn).Click += new System.EventHandler(this.StartBtn_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(32, 30, 45);
		base.ClientSize = new System.Drawing.Size(341, 114);
		base.Controls.Add((System.Windows.Forms.Control)(object)this.PortText);
		base.Controls.Add((System.Windows.Forms.Control)(object)this.StartBtn);
		base.Controls.Add(this.LblPort);
		base.Name = "FrmSocksDialog";
		base.ShowIcon = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "FrmSocksDialog";
		base.Load += new System.EventHandler(this.FrmSocksDialog_Load);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
