namespace EyeGuard
{
    partial class MainForm
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.setting_btn = new System.Windows.Forms.Button();
            this.relax_button = new System.Windows.Forms.Button();
            this.disable_button = new System.Windows.Forms.Button();
            this.about_button = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // setting_btn
            // 
            this.setting_btn.BackColor = System.Drawing.Color.Transparent;
            this.setting_btn.FlatAppearance.BorderSize = 0;
            this.setting_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.setting_btn.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.setting_btn.Location = new System.Drawing.Point(685, 8);
            this.setting_btn.Name = "setting_btn";
            this.setting_btn.Size = new System.Drawing.Size(37, 23);
            this.setting_btn.TabIndex = 0;
            this.setting_btn.Text = "设置";
            this.setting_btn.UseVisualStyleBackColor = false;
            this.setting_btn.Click += new System.EventHandler(this.setting_btn_Click);
            // 
            // relax_button
            // 
            this.relax_button.BackColor = System.Drawing.Color.Transparent;
            this.relax_button.FlatAppearance.BorderSize = 0;
            this.relax_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.relax_button.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.relax_button.Location = new System.Drawing.Point(685, 37);
            this.relax_button.Name = "relax_button";
            this.relax_button.Size = new System.Drawing.Size(37, 23);
            this.relax_button.TabIndex = 1;
            this.relax_button.Text = "休息";
            this.relax_button.UseVisualStyleBackColor = false;
            // 
            // disable_button
            // 
            this.disable_button.BackColor = System.Drawing.Color.Transparent;
            this.disable_button.FlatAppearance.BorderSize = 0;
            this.disable_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.disable_button.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.disable_button.Location = new System.Drawing.Point(685, 66);
            this.disable_button.Name = "disable_button";
            this.disable_button.Size = new System.Drawing.Size(37, 23);
            this.disable_button.TabIndex = 2;
            this.disable_button.Text = "暂停";
            this.disable_button.UseVisualStyleBackColor = false;
            this.disable_button.Click += new System.EventHandler(this.disable_button_Click);
            // 
            // about_button
            // 
            this.about_button.BackColor = System.Drawing.Color.Transparent;
            this.about_button.FlatAppearance.BorderSize = 0;
            this.about_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.about_button.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.about_button.Location = new System.Drawing.Point(685, 95);
            this.about_button.Name = "about_button";
            this.about_button.Size = new System.Drawing.Size(37, 23);
            this.about_button.TabIndex = 3;
            this.about_button.Text = "关于";
            this.about_button.UseVisualStyleBackColor = false;
            this.about_button.Click += new System.EventHandler(this.about_button_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::EyeGuard.Properties.Resources.前进;
            this.ClientSize = new System.Drawing.Size(725, 901);
            this.Controls.Add(this.about_button);
            this.Controls.Add(this.disable_button);
            this.Controls.Add(this.relax_button);
            this.Controls.Add(this.setting_btn);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.Text = "EyeGuard！路还很长，休息会儿，再出发~";
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button setting_btn;
        private System.Windows.Forms.Button relax_button;
        private System.Windows.Forms.Button disable_button;
        private System.Windows.Forms.Button about_button;
    }
}

