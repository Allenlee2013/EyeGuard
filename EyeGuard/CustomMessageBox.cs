using System;
using System.Drawing;
using System.Windows.Forms;

namespace EyeGuard
{
    public partial class CustomMessageBox : Form
    {
        public enum CustomMessageBoxIcon
        {
            None,
            Question,
            Information,
            Warning,
            Error
        }

        public static DialogResult Show(string message, string caption, MessageBoxButtons buttons, CustomMessageBoxIcon icon)
        {
            return Show(null, message, caption, buttons, icon);
        }

        public static DialogResult Show(IWin32Window owner, string message, string caption, MessageBoxButtons buttons, CustomMessageBoxIcon icon)
        {
            using (var form = new CustomMessageBox(message, caption, buttons, icon))
            {
                if (owner != null)
                {
                    form.StartPosition = FormStartPosition.CenterParent;
                    form.ShowDialog(owner);
                }
                else
                {
                    form.StartPosition = FormStartPosition.CenterScreen;
                    form.ShowDialog();
                }
                return form.DialogResult;
            }
        }

        private CustomMessageBox(string message, string caption, MessageBoxButtons buttons, CustomMessageBoxIcon icon)
        {
            InitializeComponent();

            this.Text = caption;
            this.messageLabel.Text = message;
            this.Icon = global::EyeGuard.Properties.Resources.EyeGuard_normal;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;

            // 设置图标
            switch (icon)
            {
                case CustomMessageBoxIcon.Question:
                    iconLabel.Image = SystemIcons.Question.ToBitmap();
                    break;
                case CustomMessageBoxIcon.Information:
                    iconLabel.Image = SystemIcons.Information.ToBitmap();
                    break;
                case CustomMessageBoxIcon.Warning:
                    iconLabel.Image = SystemIcons.Warning.ToBitmap();
                    break;
                case CustomMessageBoxIcon.Error:
                    iconLabel.Image = SystemIcons.Error.ToBitmap();
                    break;
                case CustomMessageBoxIcon.None:
                default:
                    iconLabel.Visible = false;
                    break;
            }

            // 设置按钮
            SetupButtons(buttons);
        }

        private void SetupButtons(MessageBoxButtons buttons)
        {
            buttonPanel.Controls.Clear();

            switch (buttons)
            {
                case MessageBoxButtons.OK:
                    AddButton("确定", DialogResult.OK);
                    break;
                case MessageBoxButtons.OKCancel:
                    AddButton("确定", DialogResult.OK);
                    AddButton("取消", DialogResult.Cancel);
                    break;
                case MessageBoxButtons.YesNo:
                    AddButton("是", DialogResult.Yes);
                    AddButton("否", DialogResult.No);
                    break;
                case MessageBoxButtons.YesNoCancel:
                    AddButton("是", DialogResult.Yes);
                    AddButton("否", DialogResult.No);
                    AddButton("取消", DialogResult.Cancel);
                    break;
                case MessageBoxButtons.RetryCancel:
                    AddButton("重试", DialogResult.Retry);
                    AddButton("取消", DialogResult.Cancel);
                    break;
                case MessageBoxButtons.AbortRetryIgnore:
                    AddButton("中止", DialogResult.Abort);
                    AddButton("重试", DialogResult.Retry);
                    AddButton("忽略", DialogResult.Ignore);
                    break;
            }
        }

        private void AddButton(string text, DialogResult result)
        {
            var button = new Button
            {
                Text = text,
                DialogResult = result,
                Width = 80,
                Height = 30,
                Font = new Font("幼圆", 9F, FontStyle.Regular),
                Margin = new Padding(5)
            };
            button.Click += (s, e) => {
                this.DialogResult = result;
                this.Close();
            };
            buttonPanel.Controls.Add(button);

            // 添加按钮后立即居中
            CenterButtons();
        }

        private void InitializeComponent()
        {
            this.mainPanel = new Panel();
            this.iconLabel = new PictureBox();
            this.messageLabel = new Label();
            this.buttonPanel = new Panel();
            this.SuspendLayout();

            // mainPanel
            this.mainPanel.Dock = DockStyle.Fill;
            this.mainPanel.Padding = new Padding(20);

            // iconLabel
            this.iconLabel.Size = new Size(32, 32);
            this.iconLabel.SizeMode = PictureBoxSizeMode.StretchImage;
            this.iconLabel.Anchor = AnchorStyles.Left | AnchorStyles.Top;

            // messageLabel
            this.messageLabel.AutoSize = true;
            this.messageLabel.Font = new Font("幼圆", 10F, FontStyle.Regular);
            this.messageLabel.TextAlign = ContentAlignment.MiddleLeft;
            this.messageLabel.MaximumSize = new Size(350, 0);
            this.messageLabel.Anchor = AnchorStyles.Left | AnchorStyles.Top;

            // buttonPanel
            this.buttonPanel.Dock = DockStyle.Bottom;
            this.buttonPanel.Height = 50;
            this.buttonPanel.Padding = new Padding(0, 10, 0, 10);
            this.buttonPanel.BackColor = Color.Transparent;

            // Form
            this.ClientSize = new Size(400, 200);
            this.Controls.Add(this.mainPanel);
            this.mainPanel.Controls.Add(this.iconLabel);
            this.mainPanel.Controls.Add(this.messageLabel);
            this.mainPanel.Controls.Add(this.buttonPanel);
            this.ResumeLayout(false);
            this.PerformLayout();

            // 在加载完成后调整布局
            this.Load += (s, e) => {
                AdjustLayout();
            };
        }

        private void AdjustLayout()
        {
            // 计算内容区域的高度
            int contentHeight = Math.Max(iconLabel.Height, messageLabel.PreferredHeight);
            int totalHeight = contentHeight + buttonPanel.Height + 40;

            // 调整窗体大小
            this.ClientSize = new Size(400, Math.Max(200, totalHeight));

            // 计算内容区域的Y位置（垂直居中）
            int contentY = (this.ClientSize.Height - buttonPanel.Height - contentHeight) / 2;

            // 图标位置
            iconLabel.Location = new Point(20, contentY);

            // 消息标签位置
            messageLabel.Location = new Point(70, contentY + (contentHeight - messageLabel.PreferredHeight) / 2);

            // 按钮居中对齐
            CenterButtons();
        }

        private void CenterButtons()
        {
            int totalButtonWidth = 0;
            foreach (Control control in buttonPanel.Controls)
            {
                if (control is Button btn)
                {
                    totalButtonWidth += btn.Width + btn.Margin.Horizontal;
                }
            }

            int startX = (buttonPanel.Width - totalButtonWidth) / 2 + buttonPanel.Margin.Left;

            foreach (Control control in buttonPanel.Controls)
            {
                if (control is Button btn)
                {
                    btn.Location = new Point(startX, (buttonPanel.Height - btn.Height) / 2);
                    startX += btn.Width + btn.Margin.Horizontal;
                }
            }
        }

        private Panel mainPanel;
        private PictureBox iconLabel;
        private Label messageLabel;
        private Panel buttonPanel;
    }
}
