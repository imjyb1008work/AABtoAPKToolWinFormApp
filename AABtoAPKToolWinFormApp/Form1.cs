using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AABtoAPKToolWinFormApp
{
	public partial class Form1 : Form
	{
		private readonly string _basePath = Application.StartupPath;

		public Form1()
		{
			InitializeComponent();
			this.txtJavaPath.Text = this.JavaPath;
			this.txtBundletool.Text = this.BundleToolPath;
			this.txtAAB.Focus();
			lblMessage.Text = string.Empty;
		}

		public string JavaPath
		{
			get
			{
				return ConfigurationManager.AppSettings["JavaPath"];
			}
		}

		public string BundleToolPath
		{
			get
			{
				return ConfigurationManager.AppSettings["BundleToolPath"];
			}
		}

		private void btnConvert_Click(object sender, EventArgs e)
		{
			lblMessage.Text = "執行中";

			try
			{
				string javaPath = this.txtJavaPath.Text;
				if (!new FileInfo(javaPath).Exists)
				{
					MessageBox.Show("Java執行檔不存在");
				}
				else
				{
					string bundletoolPath = this.txtBundletool.Text;
					if (!new FileInfo(bundletoolPath).Exists)
					{
						MessageBox.Show("Bundletool檔案不存在");
					}
					else
					{
						string aabFilePath = this.txtAAB.Text;
						FileInfo aabFilePathFileInfo = new FileInfo(aabFilePath);
						if (!aabFilePathFileInfo.Exists)
						{
							MessageBox.Show("AAB檔不存在");
						}
						else
						{
							string targetDirectoryName = aabFilePathFileInfo.DirectoryName;
							string apksPath = Path.Combine(aabFilePathFileInfo.DirectoryName, Path.GetFileNameWithoutExtension(aabFilePathFileInfo.Name) + ".apks");
							string command = string.Concat(new string[]
							{
								"-jar \"",
								bundletoolPath,
								"\" build-apks --bundle=\"",
								aabFilePath,
								"\" --output=\"",
								apksPath,
								"\" --mode=universal"
							});
							using (Process process = Process.Start(new ProcessStartInfo
							{
								FileName = javaPath,
								Arguments = command,
								RedirectStandardOutput = true,
								RedirectStandardError = true,
								UseShellExecute = false,
								CreateNoWindow = true
							}))
							{
								process.Start();
								process.StandardOutput.ReadToEnd();
								string error = process.StandardError.ReadToEnd();
								process.WaitForExit();
								if (File.Exists(apksPath))
								{
									ZipFile.ExtractToDirectory(apksPath, targetDirectoryName);
									string universalApkPath = Path.Combine(targetDirectoryName, "universal.apk");
									if (File.Exists(universalApkPath))
									{
										string apkPath = Path.Combine(targetDirectoryName, Path.GetFileNameWithoutExtension(aabFilePath) + ".apk");
										File.Copy(universalApkPath, apkPath);
										File.Delete(apksPath);
										File.Delete(Path.Combine(targetDirectoryName, "toc.pb"));
										File.Delete(universalApkPath);

										if (File.Exists(apkPath))
										{
											File.SetLastAccessTime(apkPath, DateTime.Now);
											File.SetLastWriteTime(apkPath, DateTime.Now);
										}

										lblMessage.Text = "執行完畢";
										MessageBox.Show("APK 生成成功");
									}
									else
									{
										lblMessage.Text = "執行完畢";
										MessageBox.Show("universal.apk 未生成");
									}
								}
								else
								{
									lblMessage.Text = "執行完畢";
									MessageBox.Show("APK 生成失敗" + Environment.NewLine + error);
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				lblMessage.Text = "執行完畢";
				MessageBox.Show("發生錯誤: " + ex.Message);
			}
		}
	}
}
