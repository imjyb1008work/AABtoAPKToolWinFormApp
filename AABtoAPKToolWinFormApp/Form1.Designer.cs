
namespace AABtoAPKToolWinFormApp
{
	partial class Form1
	{
		/// <summary>
		/// 設計工具所需的變數。
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// 清除任何使用中的資源。
		/// </summary>
		/// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form 設計工具產生的程式碼

		/// <summary>
		/// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
		/// 這個方法的內容。
		/// </summary>
		private void InitializeComponent()
		{
			this.label1 = new System.Windows.Forms.Label();
			this.txtJavaPath = new System.Windows.Forms.TextBox();
			this.label2 = new System.Windows.Forms.Label();
			this.txtBundletool = new System.Windows.Forms.TextBox();
			this.txtAAB = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.btnConvert = new System.Windows.Forms.Button();
			this.lblMessage = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(83, 9);
			this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(78, 16);
			this.label1.TabIndex = 0;
			this.label1.Text = "JAVA Path";
			// 
			// txtJavaPath
			// 
			this.txtJavaPath.Location = new System.Drawing.Point(168, 6);
			this.txtJavaPath.Name = "txtJavaPath";
			this.txtJavaPath.Size = new System.Drawing.Size(741, 27);
			this.txtJavaPath.TabIndex = 1;
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(45, 42);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(117, 16);
			this.label2.TabIndex = 2;
			this.label2.Text = "Bundle Tool Path";
			// 
			// txtBundletool
			// 
			this.txtBundletool.Location = new System.Drawing.Point(168, 39);
			this.txtBundletool.Name = "txtBundletool";
			this.txtBundletool.Size = new System.Drawing.Size(741, 27);
			this.txtBundletool.TabIndex = 1;
			// 
			// txtAAB
			// 
			this.txtAAB.Location = new System.Drawing.Point(168, 72);
			this.txtAAB.Name = "txtAAB";
			this.txtAAB.Size = new System.Drawing.Size(741, 27);
			this.txtAAB.TabIndex = 3;
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(91, 75);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(71, 16);
			this.label3.TabIndex = 4;
			this.label3.Tag = "AAB Path";
			this.label3.Text = "AAB Path";
			// 
			// btnConvert
			// 
			this.btnConvert.AutoSize = true;
			this.btnConvert.Location = new System.Drawing.Point(800, 114);
			this.btnConvert.Name = "btnConvert";
			this.btnConvert.Size = new System.Drawing.Size(109, 39);
			this.btnConvert.TabIndex = 5;
			this.btnConvert.Text = "轉換";
			this.btnConvert.UseVisualStyleBackColor = true;
			this.btnConvert.Click += new System.EventHandler(this.btnConvert_Click);
			// 
			// lblMessage
			// 
			this.lblMessage.Location = new System.Drawing.Point(809, 166);
			this.lblMessage.Name = "lblMessage";
			this.lblMessage.Size = new System.Drawing.Size(100, 16);
			this.lblMessage.TabIndex = 6;
			this.lblMessage.Text = "label4";
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(921, 215);
			this.Controls.Add(this.lblMessage);
			this.Controls.Add(this.btnConvert);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.txtAAB);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.txtBundletool);
			this.Controls.Add(this.txtJavaPath);
			this.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("新細明體", 12F);
			this.Margin = new System.Windows.Forms.Padding(4);
			this.Name = "Form1";
			this.Text = "AAB to APK";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox txtJavaPath;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox txtBundletool;
		private System.Windows.Forms.TextBox txtAAB;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Button btnConvert;
		private System.Windows.Forms.Label lblMessage;
	}
}

