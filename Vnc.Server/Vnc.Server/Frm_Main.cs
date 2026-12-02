#nullable disable

using System;
using System.ComponentModel;
using System.Drawing;
using System.Net;
using System.Windows.Forms;
using Vnc.Common.BinaryConverter;
using Vnc.Common.Connection.Messages;
using Vnc.Common.Connection.Messages.Requests;
using Vnc.Common.Connection.Messages.Responses;
using Vnc.Server.Connection;
using Vnc.Server.Forms;
using Vnc.Server.Handlers;
using Vnc.Server.ReverseProxy;

namespace Vnc.Server;

public class Frm_Main : Form, IServerEvents
{
	private Listener _listener;

	private IContainer components;

	private Panel RightPanel;

	private Panel LeftPanel;

	private Panel TopPanel;

	private Panel BottomPanel;

	private Panel MiddlePanel;

	private ImageList ResizeList;

	private ContextMenuStrip ListClientsContextMenu;

	private ToolStripMenuItem testToolStripMenuItem;

	private ToolStripMenuItem socks5ToolStripMenuItem;

	private TabControl TabManager;

	private TabPage ClientsTab;

	private TabPage tabPage2;

	private ListView ListClients;

	private ColumnHeader UsernameCh;

	private ColumnHeader IpAddressCh;

	private ColumnHeader ProcessNameCh;

	private ColumnHeader ArchitectureCh;

	private ListView LstSocks;

	private ColumnHeader UsernameCh2;

	private ColumnHeader PortCh;

	private ContextMenuStrip LstSocksContextMenu;

	private ToolStripMenuItem removeToolStripMenuItem;

	private ToolStripMenuItem exitToolStripMenuItem;

	public Frm_Main()
	{
		BinaryConverter.RegisterTypes(typeof(IMessage));
		InitializeComponent();
		_listener = new Listener(IPAddress.Any, 1000, this);
	}

	private async void Frm_Main_Load(object sender, EventArgs e)
	{
		await _listener.StartListening();
	}

	public void AddClientToListView(Client client, AuthResponse msg)
	{
		if (IsDisposed || Disposing)
		{
			return;
		}
		if (InvokeRequired)
		{
			BeginInvoke(new Action(() => AddClientToListView(client, msg)));
			return;
		}
		var item = new ListViewItem(msg.Username);
		item.SubItems.Add(client.IpAddress);
		item.SubItems.Add(msg.Processname);
		item.SubItems.Add(msg.Architecture);
		item.Tag = client;
		ListClients.Items.Add(item);
		client.Username = msg.Username;
	}

	public void DeleteClientFromListView(Client client)
	{
		if (IsDisposed || Disposing)
		{
			return;
		}
		if (InvokeRequired)
		{
			BeginInvoke(new Action(() => DeleteClientFromListView(client)));
			return;
		}
		if (client.HiddenDesktop != null && !client.HiddenDesktop.IsDisposed)
		{
			client.HiddenDesktop.Close();
		}
		if (client.Monitors != null && !client.Monitors.IsDisposed)
		{
			client.Monitors.Close();
		}
		for (int index = ListClients.Items.Count - 1; index >= 0; index--)
		{
			if (ListClients.Items[index].Tag == client)
			{
				ListClients.Items.RemoveAt(index);
			}
		}
		for (int index = LstSocks.Items.Count - 1; index >= 0; index--)
		{
			var server = (SocksServer)LstSocks.Items[index].Tag;
			if (server.Client == client)
			{
				LstSocks.Items.RemoveAt(index);
				server.Stop();
			}
		}
	}

	private async void testToolStripMenuItem_Click(object sender, EventArgs e)
	{
		foreach (ListViewItem selectedItem in ListClients.SelectedItems)
		{
			Client client = (Client)selectedItem.Tag;
			if (client.Monitors == null || client.Monitors.IsDisposed)
			{
				client.Monitors = new Frm_Monitors(client);
			}
			client.Monitors.Show();
			client.Monitors.BringToFront();
			await client.SendMessageAsync<GetMonitorsRequest>();
		}
	}

	private void socks5ToolStripMenuItem_Click(object sender, EventArgs e)
	{
		foreach (ListViewItem selectedItem in ListClients.SelectedItems)
		{
			new FrmSocksDialog((Client)selectedItem.Tag, this).ShowDialog();
		}
	}

	public void AddSocksToListView(SocksServer server)
	{
		ListViewItem listViewItem = new ListViewItem(server.Client.Username);
		listViewItem.SubItems.Add(server.Port.ToString());
		listViewItem.Tag = server;
		LstSocks.Items.Add(listViewItem);
		listViewItem.Selected = true;
		TabManager.SelectTab(1);
	}

	public void SelectSocksItemBySocksServer(SocksServer server)
	{
		foreach (ListViewItem item in LstSocks.Items)
		{
			if (item.Tag == server)
			{
				item.Selected = true;
			}
		}
		TabManager.SelectTab(1);
	}

	private void removeToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (ListClients.SelectedItems.Count <= 0)
		{
			return;
		}
		foreach (ListViewItem selectedItem in LstSocks.SelectedItems)
		{
			((SocksServer)selectedItem.Tag).Stop();
			selectedItem.Remove();
			MessageBox.Show("Socks Removed");
		}
	}

	private async void exitToolStripMenuItem_Click(object sender, EventArgs e)
	{
		foreach (ListViewItem selectedItem in ListClients.SelectedItems)
		{
			await ((Client)selectedItem.Tag).SendMessageAsync<SendExitRequest>();
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			_listener?.Dispose();
			components?.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		this.RightPanel = new System.Windows.Forms.Panel();
		this.LeftPanel = new System.Windows.Forms.Panel();
		this.TopPanel = new System.Windows.Forms.Panel();
		this.BottomPanel = new System.Windows.Forms.Panel();
		this.MiddlePanel = new System.Windows.Forms.Panel();
		this.TabManager = new System.Windows.Forms.TabControl();
		this.ClientsTab = new System.Windows.Forms.TabPage();
		this.ListClients = new System.Windows.Forms.ListView();
		this.UsernameCh = new System.Windows.Forms.ColumnHeader();
		this.IpAddressCh = new System.Windows.Forms.ColumnHeader();
		this.ProcessNameCh = new System.Windows.Forms.ColumnHeader();
		this.ArchitectureCh = new System.Windows.Forms.ColumnHeader();
		this.ListClientsContextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.testToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.socks5ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.tabPage2 = new System.Windows.Forms.TabPage();
		this.LstSocks = new System.Windows.Forms.ListView();
		this.UsernameCh2 = new System.Windows.Forms.ColumnHeader();
		this.PortCh = new System.Windows.Forms.ColumnHeader();
		this.LstSocksContextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.removeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ResizeList = new System.Windows.Forms.ImageList(this.components);
		this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.MiddlePanel.SuspendLayout();
		this.TabManager.SuspendLayout();
		this.ClientsTab.SuspendLayout();
		this.ListClientsContextMenu.SuspendLayout();
		this.tabPage2.SuspendLayout();
		this.LstSocksContextMenu.SuspendLayout();
		base.SuspendLayout();
		this.RightPanel.Dock = System.Windows.Forms.DockStyle.Right;
		this.RightPanel.Location = new System.Drawing.Point(911, 0);
		this.RightPanel.Name = "RightPanel";
		this.RightPanel.Size = new System.Drawing.Size(36, 515);
		this.RightPanel.TabIndex = 0;
		this.LeftPanel.Dock = System.Windows.Forms.DockStyle.Left;
		this.LeftPanel.Location = new System.Drawing.Point(0, 0);
		this.LeftPanel.Name = "LeftPanel";
		this.LeftPanel.Size = new System.Drawing.Size(27, 515);
		this.LeftPanel.TabIndex = 1;
		this.TopPanel.Dock = System.Windows.Forms.DockStyle.Top;
		this.TopPanel.Location = new System.Drawing.Point(27, 0);
		this.TopPanel.Name = "TopPanel";
		this.TopPanel.Size = new System.Drawing.Size(884, 41);
		this.TopPanel.TabIndex = 0;
		this.BottomPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.BottomPanel.Location = new System.Drawing.Point(27, 464);
		this.BottomPanel.Name = "BottomPanel";
		this.BottomPanel.Size = new System.Drawing.Size(884, 51);
		this.BottomPanel.TabIndex = 0;
		this.MiddlePanel.Controls.Add(this.TabManager);
		this.MiddlePanel.Dock = System.Windows.Forms.DockStyle.Fill;
		this.MiddlePanel.Location = new System.Drawing.Point(27, 41);
		this.MiddlePanel.Name = "MiddlePanel";
		this.MiddlePanel.Size = new System.Drawing.Size(884, 423);
		this.MiddlePanel.TabIndex = 2;
		this.TabManager.Controls.Add(this.ClientsTab);
		this.TabManager.Controls.Add(this.tabPage2);
		this.TabManager.Dock = System.Windows.Forms.DockStyle.Fill;
		this.TabManager.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TabManager.Location = new System.Drawing.Point(0, 0);
		this.TabManager.Name = "TabManager";
		this.TabManager.SelectedIndex = 0;
		this.TabManager.Size = new System.Drawing.Size(884, 423);
		this.TabManager.TabIndex = 3;
		this.ClientsTab.Controls.Add(this.ListClients);
		this.ClientsTab.Location = new System.Drawing.Point(4, 29);
		this.ClientsTab.Name = "ClientsTab";
		this.ClientsTab.Padding = new System.Windows.Forms.Padding(3);
		this.ClientsTab.Size = new System.Drawing.Size(876, 390);
		this.ClientsTab.TabIndex = 0;
		this.ClientsTab.Text = "Clients";
		this.ClientsTab.UseVisualStyleBackColor = true;
		this.ListClients.AutoArrange = false;
		this.ListClients.BackColor = System.Drawing.Color.FromArgb(11, 7, 17);
		this.ListClients.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.ListClients.Columns.AddRange(new System.Windows.Forms.ColumnHeader[4] { this.UsernameCh, this.IpAddressCh, this.ProcessNameCh, this.ArchitectureCh });
		this.ListClients.ContextMenuStrip = this.ListClientsContextMenu;
		this.ListClients.Dock = System.Windows.Forms.DockStyle.Fill;
		this.ListClients.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ListClients.ForeColor = System.Drawing.Color.FromArgb(235, 42, 83);
		this.ListClients.FullRowSelect = true;
		this.ListClients.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
		this.ListClients.HideSelection = false;
		this.ListClients.HoverSelection = true;
		this.ListClients.Location = new System.Drawing.Point(3, 3);
		this.ListClients.MultiSelect = false;
		this.ListClients.Name = "ListClients";
		this.ListClients.Size = new System.Drawing.Size(870, 384);
		this.ListClients.TabIndex = 4;
		this.ListClients.UseCompatibleStateImageBehavior = false;
		this.ListClients.View = System.Windows.Forms.View.Details;
		this.UsernameCh.Text = "Username";
		this.UsernameCh.Width = 200;
		this.IpAddressCh.Text = "IpAddress";
		this.IpAddressCh.Width = 200;
		this.ProcessNameCh.Text = "Process Name";
		this.ProcessNameCh.Width = 200;
		this.ArchitectureCh.Text = "Architecture";
		this.ArchitectureCh.Width = 120;
		this.ListClientsContextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.testToolStripMenuItem, this.socks5ToolStripMenuItem, this.exitToolStripMenuItem });
		this.ListClientsContextMenu.Name = "ListClientsContextMenu";
		this.ListClientsContextMenu.Size = new System.Drawing.Size(181, 92);
		this.testToolStripMenuItem.Name = "testToolStripMenuItem";
		this.testToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
		this.testToolStripMenuItem.Text = "Remote Desktop";
		this.testToolStripMenuItem.Click += new System.EventHandler(this.testToolStripMenuItem_Click);
		this.socks5ToolStripMenuItem.Name = "socks5ToolStripMenuItem";
		this.socks5ToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
		this.socks5ToolStripMenuItem.Text = "Socks5";
		this.socks5ToolStripMenuItem.Click += new System.EventHandler(this.socks5ToolStripMenuItem_Click);
		this.tabPage2.Controls.Add(this.LstSocks);
		this.tabPage2.Location = new System.Drawing.Point(4, 29);
		this.tabPage2.Name = "tabPage2";
		this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage2.Size = new System.Drawing.Size(876, 390);
		this.tabPage2.TabIndex = 1;
		this.tabPage2.Text = "Network";
		this.tabPage2.UseVisualStyleBackColor = true;
		this.LstSocks.BackColor = System.Drawing.Color.FromArgb(11, 7, 17);
		this.LstSocks.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.LstSocks.Columns.AddRange(new System.Windows.Forms.ColumnHeader[2] { this.UsernameCh2, this.PortCh });
		this.LstSocks.ContextMenuStrip = this.LstSocksContextMenu;
		this.LstSocks.Dock = System.Windows.Forms.DockStyle.Fill;
		this.LstSocks.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LstSocks.ForeColor = System.Drawing.Color.FromArgb(235, 42, 83);
		this.LstSocks.FullRowSelect = true;
		this.LstSocks.HideSelection = false;
		this.LstSocks.Location = new System.Drawing.Point(3, 3);
		this.LstSocks.Name = "LstSocks";
		this.LstSocks.Size = new System.Drawing.Size(870, 384);
		this.LstSocks.TabIndex = 0;
		this.LstSocks.UseCompatibleStateImageBehavior = false;
		this.LstSocks.View = System.Windows.Forms.View.Details;
		this.UsernameCh2.Text = "Username";
		this.UsernameCh2.Width = 200;
		this.PortCh.Text = "Port";
		this.PortCh.Width = 100;
		this.LstSocksContextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.removeToolStripMenuItem });
		this.LstSocksContextMenu.Name = "LstSocksContextMenu";
		this.LstSocksContextMenu.Size = new System.Drawing.Size(118, 26);
		this.removeToolStripMenuItem.Name = "removeToolStripMenuItem";
		this.removeToolStripMenuItem.Size = new System.Drawing.Size(117, 22);
		this.removeToolStripMenuItem.Text = "Remove";
		this.removeToolStripMenuItem.Click += new System.EventHandler(this.removeToolStripMenuItem_Click);
		this.ResizeList.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
		this.ResizeList.ImageSize = new System.Drawing.Size(1, 50);
		this.ResizeList.TransparentColor = System.Drawing.Color.Transparent;
		this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
		this.exitToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
		this.exitToolStripMenuItem.Text = "Exit";
		this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
		this.BackColor = System.Drawing.Color.FromArgb(32, 30, 45);
		base.ClientSize = new System.Drawing.Size(947, 515);
		base.Controls.Add(this.MiddlePanel);
		base.Controls.Add(this.BottomPanel);
		base.Controls.Add(this.TopPanel);
		base.Controls.Add(this.LeftPanel);
		base.Controls.Add(this.RightPanel);
		base.Name = "Frm_Main";
		base.ShowIcon = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Dark Hvnc";
		base.Load += new System.EventHandler(this.Frm_Main_Load);
		this.MiddlePanel.ResumeLayout(false);
		this.TabManager.ResumeLayout(false);
		this.ClientsTab.ResumeLayout(false);
		this.ListClientsContextMenu.ResumeLayout(false);
		this.tabPage2.ResumeLayout(false);
		this.LstSocksContextMenu.ResumeLayout(false);
		base.ResumeLayout(false);
	}
}
