namespace Flow2LayoutAdminClient
{
    partial class Form_RfaExtractor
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
            this.label1 = new System.Windows.Forms.Label();
            this.textBox_FilePathToAdd = new System.Windows.Forms.TextBox();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.button_Extractor = new System.Windows.Forms.Button();
            this.textBox_Log = new System.Windows.Forms.TextBox();
            this.button_AddPath = new System.Windows.Forms.Button();
            this.button_Import = new System.Windows.Forms.Button();
            this.button_PickFamilyInstance = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "文件地址：";
            // 
            // textBox_FilePathToAdd
            // 
            this.textBox_FilePathToAdd.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox_FilePathToAdd.Location = new System.Drawing.Point(74, 15);
            this.textBox_FilePathToAdd.Name = "textBox_FilePathToAdd";
            this.textBox_FilePathToAdd.Size = new System.Drawing.Size(444, 21);
            this.textBox_FilePathToAdd.TabIndex = 1;
            // 
            // listBox1
            // 
            this.listBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 12;
            this.listBox1.Location = new System.Drawing.Point(12, 42);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(668, 220);
            this.listBox1.TabIndex = 2;
            this.listBox1.DoubleClick += new System.EventHandler(this.listBox1_DoubleClick);
            // 
            // button_Extractor
            // 
            this.button_Extractor.Location = new System.Drawing.Point(12, 274);
            this.button_Extractor.Name = "button_Extractor";
            this.button_Extractor.Size = new System.Drawing.Size(82, 34);
            this.button_Extractor.TabIndex = 3;
            this.button_Extractor.Text = "开始提取";
            this.button_Extractor.UseVisualStyleBackColor = true;
            this.button_Extractor.Click += new System.EventHandler(this.button_Extractor_Click);
            // 
            // textBox_Log
            // 
            this.textBox_Log.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox_Log.Location = new System.Drawing.Point(12, 317);
            this.textBox_Log.Multiline = true;
            this.textBox_Log.Name = "textBox_Log";
            this.textBox_Log.ReadOnly = true;
            this.textBox_Log.Size = new System.Drawing.Size(668, 284);
            this.textBox_Log.TabIndex = 4;
            // 
            // button_AddPath
            // 
            this.button_AddPath.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_AddPath.Location = new System.Drawing.Point(524, 13);
            this.button_AddPath.Name = "button_AddPath";
            this.button_AddPath.Size = new System.Drawing.Size(75, 23);
            this.button_AddPath.TabIndex = 5;
            this.button_AddPath.Text = "添加";
            this.button_AddPath.UseVisualStyleBackColor = true;
            this.button_AddPath.Click += new System.EventHandler(this.button_AddPath_Click);
            // 
            // button_Import
            // 
            this.button_Import.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_Import.Location = new System.Drawing.Point(605, 13);
            this.button_Import.Name = "button_Import";
            this.button_Import.Size = new System.Drawing.Size(75, 23);
            this.button_Import.TabIndex = 6;
            this.button_Import.Text = "导入";
            this.button_Import.UseVisualStyleBackColor = true;
            this.button_Import.Click += new System.EventHandler(this.button_Import_Click);
            // 
            // button_PickFamilyInstance
            // 
            this.button_PickFamilyInstance.Location = new System.Drawing.Point(100, 274);
            this.button_PickFamilyInstance.Name = "button_PickFamilyInstance";
            this.button_PickFamilyInstance.Size = new System.Drawing.Size(82, 34);
            this.button_PickFamilyInstance.TabIndex = 7;
            this.button_PickFamilyInstance.Text = "选择族实例";
            this.button_PickFamilyInstance.UseVisualStyleBackColor = true;
            this.button_PickFamilyInstance.Click += new System.EventHandler(this.button_PickFamilyInstance_Click);
            // 
            // Form_RfaExtractor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(692, 613);
            this.Controls.Add(this.button_PickFamilyInstance);
            this.Controls.Add(this.button_Import);
            this.Controls.Add(this.button_AddPath);
            this.Controls.Add(this.textBox_Log);
            this.Controls.Add(this.button_Extractor);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.textBox_FilePathToAdd);
            this.Controls.Add(this.label1);
            this.Name = "Form_RfaExtractor";
            this.Text = "Form_RfaExtractor";
            this.Load += new System.EventHandler(this.Form_RfaExtractor_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox_FilePathToAdd;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button button_Extractor;
        private System.Windows.Forms.TextBox textBox_Log;
        private System.Windows.Forms.Button button_AddPath;
        private System.Windows.Forms.Button button_Import;
        private System.Windows.Forms.Button button_PickFamilyInstance;
    }
}