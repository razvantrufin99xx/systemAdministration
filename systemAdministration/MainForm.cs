/*
 * Created by SharpDevelop.
 * User: razvan
 * Date: 9/21/2025
 * Time: 11:24 AM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace systemAdministration
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		public string[] Chapters = 
		{
			"Settings","ControlPanel","MSDOScmdline","PowerShell","VBScript","JSScript","Script","Bash"
		};
		public string[] Settings = 
		{
			"System","Devices","MobileDevices","NetworkInternet","Personalisation","Apps",
			"Accounts","TimeLanguage","Gaming","EAsoOfAccess","Search","Privacy","UpdateSecurity"
		};
		public string[] ControlPanel = 
		{
			"AdministrationTools","AutoPlay","BackUpRestore","BitLockerDriveEncryption",
			"ColorManagement","CredentialManager","DateTime","DeafultPrograms","DeviceManager",
			"DevicsePrinters","EaseOfAccessCenter","FileExplorerOptions","FileHistory","Fonts","IndexingOptions"
				,"IntelComputingImprovingProgram","InternetOptions","Java32Bits",
			"Keyboard","MaiMicrosoftOutlook","Mouse","NetwrokSharingCenter","PhoneModem","PowerOptions",
			"ProgramFeatures","Recovery","Region","RemoteAppDesktopConnections",
			"SecurityMaintainance","SiSoftwareSandra","Sound","SpeechRecognition","StorageSpaces",
			"SyncCenter","System","TaskNavigation","Troubleshooting","UserAccounts","WindowsDefenderFirewall",
			"WorkFolders"
		
		};
		
		public string[] AdministrationTools = 
		{
			 "Component Services",
			 "Computer Management", 
			 "Defragment and Optimize Drives",
			 "Disk Cleanup ",
			 "Event Viewer", 
			 "iSCSI Initiator ",
			 "Memory Diagnostics Tool", 
			 "ODBC Data Sources (32-bit) ",
			 "ODBC Data Sources (64-bit)", 
			 "Performance Monitor ",
			 "Print Management ",
			 "RecoveryDrive ",
			 "Registry Editor ",
			 "Resource Monitor ",
			 "Security Configuration Management ",
			 "Services ",
			 "System Configuration", 
			 "System Information ",
			 "Task Scheduler ",
			 "Windows Defender Firewall with Advanced Security"
			
		};
		/*
		 "","","","","","","","",""
				"","","","","","","","",""
		 */
		void MainFormLoad(object sender, EventArgs e)
		{
			
		}
		public void loadIntoCombo(ref string[] rsl, ref ComboBox rcb)
		{
			rcb.Items.Clear();
			for(int i = 0 ; i < rsl.Length ; i++)
			{
				rcb.Items.Add(rsl[i]);
				Refresh();
			}
			
		}
		void Button1Click(object sender, EventArgs e)
		{
			loadIntoCombo(ref this.Chapters,ref this.comboBox1);
		}
		void Button2Click(object sender, EventArgs e)
		{
			if(this.button2.Text=="ControlPanel")
			{
				loadIntoCombo(ref this.ControlPanel,ref this.comboBox2);
			}
			if(this.button2.Text=="Settings")
			{
				loadIntoCombo(ref this.Settings,ref this.comboBox2);
			}
		}
		void ComboBox1SelectedIndexChanged(object sender, EventArgs e)
		{
			this.button2.Text = this.comboBox1.SelectedItem.ToString();
		}
		void Button3Click(object sender, EventArgs e)
		{
			if(this.button3.Text=="AdministrationTools")
			{
				loadIntoCombo(ref this.AdministrationTools,ref this.comboBox3);
			}
		}
		void ComboBox2SelectedIndexChanged(object sender, EventArgs e)
		{
			this.button3.Text = this.comboBox2.SelectedItem.ToString();
		}
		void ComboBox3SelectedIndexChanged(object sender, EventArgs e)
		{
			this.button4.Text = this.comboBox3.SelectedItem.ToString();
		}
		void Button4Click(object sender, EventArgs e)
		{
			//executa cpl sau exe aici 
		}
	}
}
