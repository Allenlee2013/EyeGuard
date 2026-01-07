using System;
using System.Drawing;
using System.Windows.Forms;

namespace EyeGuard
{
    public class ColoredListBox : ListBox
    {
        public ColoredListBox()
        {
            this.DrawMode = DrawMode.OwnerDrawFixed;
            this.ItemHeight = 18;
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index >= 0 && e.Index < Items.Count)
            {
                var item = Items[e.Index] as ReminderItem;
                e.DrawBackground();
                e.DrawFocusRectangle();

                if (item != null)
                {
                    Color textColor = item.IsEnabled ? Color.Black : Color.Gray;

                    using (var brush = new SolidBrush(textColor))
                    {
                        string displayText = item.ToString();
                        e.Graphics.DrawString(displayText, Font, brush, e.Bounds.Left, e.Bounds.Top + 2);
                    }
                }

                e.DrawFocusRectangle();
            }

            base.OnDrawItem(e);
        }
    }
}
