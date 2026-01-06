using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        string currentFilePath = "";
        bool isDirty = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void mnuCopy_Click(object sender, EventArgs e)
        {
            rtbEditor.Copy();
        }

        private void mnuPaste_Click(object sender, EventArgs e)
        {
            rtbEditor.Paste();
        }

        private void mnuFont_Click(object sender, EventArgs e)
        {
            using (FontDialog f = new FontDialog())
            {
                f.Font = rtbEditor.SelectionFont ?? rtbEditor.Font;

                if (f.ShowDialog() == DialogResult.OK)
                    rtbEditor.SelectionFont = f.Font;
            }
        }

        private void mnuColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog cd = new ColorDialog())
            {
                if (cd.ShowDialog() == DialogResult.OK)
                    rtbEditor.SelectionColor = cd.Color;
            }
        }


        private void mnuSaveAs_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Text (*.txt)|*.txt|Rich Text (*.rtf)|*.rtf";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    if (Path.GetExtension(sfd.FileName) == ".rtf")
                        rtbEditor.SaveFile(sfd.FileName, RichTextBoxStreamType.RichText);
                    else
                        rtbEditor.SaveFile(sfd.FileName, RichTextBoxStreamType.PlainText);
                }
            }
        }

        private void mnuOpen_Click_1(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Text (*.txt)|*.txt|Rich Text (*.rtf)|*.rtf";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    if (Path.GetExtension(ofd.FileName) == ".rtf")
                        rtbEditor.LoadFile(ofd.FileName, RichTextBoxStreamType.RichText);
                    else
                        rtbEditor.LoadFile(ofd.FileName, RichTextBoxStreamType.PlainText);
                }
            }
        }
        private bool ConfirmSaveIfDirty()
        {
            if (!isDirty) return true;

            var result = MessageBox.Show(
                "Bạn có muốn lưu thay đổi không?",
                "Mini Word",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
                mnuSave_Click(null, null);

            return result != DialogResult.Cancel;
        }
        private void mnuNew_Click(object sender, EventArgs e)
        {
            if (!ConfirmSaveIfDirty())
                return;

            rtbEditor.Clear();
            currentFilePath = "";
            isDirty = false;
            Text = "Mini Word";
        }

        private void mnuSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                mnuSaveAs_Click(sender, e);
                return;
            }

            if (Path.GetExtension(currentFilePath) == ".rtf")
                rtbEditor.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
            else
                rtbEditor.SaveFile(currentFilePath, RichTextBoxStreamType.PlainText);

            isDirty = false;
            Text = "Mini Word - " + Path.GetFileName(currentFilePath);
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
