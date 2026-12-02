#nullable disable

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Vnc.Common.Connection.Messages.Responses;
using Monitor = Vnc.Common.Models.Monitor;
using Vnc.Server.Connection;

namespace Vnc.Server.Forms;

public class Frm_Monitors : Form
{
	private readonly Client _client;

	private IContainer components;

	private ListView LstMonitors;

	private ColumnHeader SourceCh;

	private ColumnHeader ResolutionCh;

	private ColumnHeader PrimaryCh;

	private ImageList imgList;

	public Frm_Monitors(Client client)
	{
		InitializeComponent();
		_client = client;
	}

	public void AddMonitors(GetMonitorsResponse msg)
	{
		IEnumerable<ListViewItem> source = msg.Monitors.Select((Monitor monitor) => new ListViewItem(monitor.Name.Replace("\\\\.\\", ""))
		{
			SubItems = 
			{
				$"{monitor.Width}x{monitor.Height}",
				monitor.IsPrimary.ToString()
			},
			ImageIndex = 0,
			Tag = monitor
		});
		LstMonitors.Items.Clear();
		LstMonitors.Items.AddRange(source.ToArray());
	}

	private void Frm_Monitors_Load(object sender, EventArgs e)
	{
		Text = _client.Username + " - Monitors";
	}

	private void LstMonitors_DoubleClick(object sender, EventArgs e)
	{
		if (LstMonitors.SelectedIndices.Count == 1)
		{
			Monitor monitor = (Monitor)LstMonitors.SelectedItems[0].Tag;
			if (_client.HiddenDesktop == null || _client.HiddenDesktop.IsDisposed)
			{
				_client.HiddenDesktop = new Frm_HiddenDesktop(_client, monitor);
			}
			_client.HiddenDesktop.Show();
		}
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
		this.components = new System.ComponentModel.Container();
		this.LstMonitors = new System.Windows.Forms.ListView();
		this.SourceCh = new System.Windows.Forms.ColumnHeader();
		this.ResolutionCh = new System.Windows.Forms.ColumnHeader();
		this.PrimaryCh = new System.Windows.Forms.ColumnHeader();
		this.imgList = new System.Windows.Forms.ImageList(this.components);
		base.SuspendLayout();
		this.LstMonitors.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.LstMonitors.BackColor = System.Drawing.Color.FromArgb(11, 7, 17);
		this.LstMonitors.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.LstMonitors.Columns.AddRange(new System.Windows.Forms.ColumnHeader[3] { this.SourceCh, this.ResolutionCh, this.PrimaryCh });
		this.LstMonitors.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LstMonitors.ForeColor = System.Drawing.SystemColors.Window;
		this.LstMonitors.FullRowSelect = true;
		this.LstMonitors.HideSelection = false;
		this.LstMonitors.Location = new System.Drawing.Point(12, 12);
		this.LstMonitors.MultiSelect = false;
		this.LstMonitors.Name = "LstMonitors";
		this.LstMonitors.Size = new System.Drawing.Size(397, 247);
		this.LstMonitors.SmallImageList = this.imgList;
		this.LstMonitors.TabIndex = 0;
		this.LstMonitors.UseCompatibleStateImageBehavior = false;
		this.LstMonitors.View = System.Windows.Forms.View.Details;
		this.LstMonitors.DoubleClick += new System.EventHandler(this.LstMonitors_DoubleClick);
		this.SourceCh.Text = "Source";
		this.SourceCh.Width = 150;
		this.ResolutionCh.Text = "Resolution";
		this.ResolutionCh.Width = 150;
		this.PrimaryCh.Text = "Primary";
		this.PrimaryCh.Width = 80;
		using (var stream = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("Vnc.Server.Forms.Simple_Monitor_Icon.png")!)
		using (var source = System.Drawing.Image.FromStream(stream))
		{
			this.imgList.Images.Add("Simple_Monitor_Icon.png", new System.Drawing.Bitmap(source));
		}
		this.imgList.TransparentColor = System.Drawing.Color.Transparent;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(32, 30, 45);
		base.ClientSize = new System.Drawing.Size(421, 271);
		base.Controls.Add(this.LstMonitors);
		base.Name = "Frm_Monitors";
		base.ShowIcon = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		base.Load += new System.EventHandler(this.Frm_Monitors_Load);
		base.ResumeLayout(false);
	}
}
