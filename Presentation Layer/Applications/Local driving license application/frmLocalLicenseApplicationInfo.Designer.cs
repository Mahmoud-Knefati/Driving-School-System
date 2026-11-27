namespace PresentationLayer.Applications.Local_driving_license_application
{
    partial class frmLocalLicenseApplicationInfo
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnClose = new System.Windows.Forms.Button();
            this.ctrlLocalLicenseApplicationInfo1 = new PresentationLayer.Applications.Local_driving_license_application.CtrlLocalLicenseApplicationInfo();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 10F);
            this.btnClose.Image = global::PresentationLayer.Properties.Resources.Close_32;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(735, 391);
            this.btnClose.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(169, 37);
            this.btnClose.TabIndex = 11;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ctrlLocalLicenseApplicationInfo1
            // 
            this.ctrlLocalLicenseApplicationInfo1.BackColor = System.Drawing.Color.White;
            this.ctrlLocalLicenseApplicationInfo1.Font = new System.Drawing.Font("Tahoma", 10F);
            this.ctrlLocalLicenseApplicationInfo1.Location = new System.Drawing.Point(0, 0);
            this.ctrlLocalLicenseApplicationInfo1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ctrlLocalLicenseApplicationInfo1.Name = "ctrlLocalLicenseApplicationInfo1";
            this.ctrlLocalLicenseApplicationInfo1.Size = new System.Drawing.Size(926, 383);
            this.ctrlLocalLicenseApplicationInfo1.TabIndex = 12;
            // 
            // frmLocalLicenseApplicationInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(913, 441);
            this.Controls.Add(this.ctrlLocalLicenseApplicationInfo1);
            this.Controls.Add(this.btnClose);
            this.Font = new System.Drawing.Font("Tahoma", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmLocalLicenseApplicationInfo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Local license application info";
            this.Load += new System.EventHandler(this.frmLocalLicenseApplicationInfo_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnClose;
        private CtrlLocalLicenseApplicationInfo ctrlLocalLicenseApplicationInfo1;
    }
}