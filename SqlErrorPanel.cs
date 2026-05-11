using ScriptFormatter.Core.Errors;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace VenkatSQLFormatter//NppDemo
{
    public sealed class SqlErrorPanel : Form
    {
        private readonly ListView _list;

        private readonly List<SqlErrorInfo> _errors;

        public event Action<int, int> ErrorDoubleClicked;

        public SqlErrorPanel()
        {
            Text = "SQL Errors";

            _errors = new List<SqlErrorInfo>();

            _list = new ListView();

            _list.Dock = DockStyle.Fill;
            _list.View = View.Details;
            _list.FullRowSelect = true;
            _list.GridLines = true;
            _list.HideSelection = false;
            _list.MultiSelect = false;

            _list.Font = new Font("Segoe UI", 9);

            _list.BorderStyle = BorderStyle.None;

            _list.HeaderStyle =
                ColumnHeaderStyle.Nonclickable;
            _list.OwnerDraw = true;
            _list.DrawColumnHeader += DrawColumnHeader;
            _list.DrawItem += DrawItem;
            _list.DrawSubItem += DrawSubItem;

            _list.Columns.Add("Ln", 60);
            _list.Columns.Add("Col", 60);
            _list.Columns.Add("Error Message", 900);

            _list.DoubleClick += OnDoubleClick;
            _list.Resize += OnResize;

            Controls.Add(_list);
        }

        private void DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            using (SolidBrush backBrush =
         new SolidBrush(Color.FromArgb(245, 245, 245)))
            {
                e.Graphics.FillRectangle(
                    backBrush,
                    e.Bounds);
            }

            using (Pen borderPen =
                new Pen(Color.FromArgb(220, 220, 220)))
            {
                e.Graphics.DrawRectangle(
                    borderPen,
                    e.Bounds);
            }

            TextRenderer.DrawText(
                e.Graphics,
                e.Header.Text,
                new Font("Segoe UI", 9F, FontStyle.Bold),
                e.Bounds,
                Color.Black,
                TextFormatFlags.Left |
                TextFormatFlags.VerticalCenter);
        }

        private void DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            e.DrawDefault = true;

        }

        private void DrawItem(object sender, DrawListViewItemEventArgs e)
        {
            e.DrawDefault = true;
        }

        public void ShowErrors(IList<SqlErrorInfo> errors)
        {
            _list.BeginUpdate();

            try
            {
                _list.Items.Clear();

                _errors.Clear();

                if (errors == null || errors.Count == 0)
                {
                    var item = new ListViewItem("-");

                    item.SubItems.Add("-");
                    item.SubItems.Add("No SQL parse errors.");

                    _list.Items.Add(item);

                    ResizeLastColumn();

                    return;
                }

                foreach (SqlErrorInfo err in errors)
                {
                    _errors.Add(err);

                    var item =
                        new ListViewItem(err.Line.ToString());

                    item.SubItems.Add(
                        err.Column.ToString());

                    item.SubItems.Add(
                        err.Message);

                    _list.Items.Add(item);
                }

                ResizeLastColumn();
            }
            finally
            {
                _list.EndUpdate();
            }
        }

        private void OnDoubleClick(
            object sender,
            EventArgs e)
        {
            if (_list.SelectedIndices.Count == 0)
            {
                return;
            }

            int index =
                _list.SelectedIndices[0];

            if (index < 0 ||
                index >= _errors.Count)
            {
                return;
            }

            SqlErrorInfo err =
                _errors[index];

            ErrorDoubleClicked?.Invoke(
                err.Line,
                err.Column);
        }

        private void OnResize(
            object sender,
            EventArgs e)
        {
            ResizeLastColumn();
        }

        private void ResizeLastColumn()
        {
            if (_list.Columns.Count < 3)
            {
                return;
            }

            int usedWidth =
                _list.Columns[0].Width +
                _list.Columns[1].Width +
                25;

            int width =
                _list.ClientSize.Width -
                usedWidth;

            if (width < 300)
            {
                width = 300;
            }

            _list.Columns[2].Width =
                width;
        }

        protected override void OnShown(
            EventArgs e)
        {
            base.OnShown(e);

            ActiveControl = null;
        }

        protected override void OnFormClosing(
            FormClosingEventArgs e)
        {
            e.Cancel = true;

            Hide();
        }
    }
}
