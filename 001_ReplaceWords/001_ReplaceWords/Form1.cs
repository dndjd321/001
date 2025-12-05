using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _001_ReplaceWords
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Initialize();   
        }

        private void btn_uploadFile_Click(object sender, EventArgs e)
        {
            UploadFile();
        }

        private void btn_replace_Click(object sender, EventArgs e)
        {
            ChangeWord();
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            SaveToDesktop(tb_afterSentense);
        }

        private void btn_copy_Click(object sender, EventArgs e)
        {
            CopyToClipboard(tb_afterSentense);
        }

        private void btn_guide_Click(object sender, EventArgs e)
        {
            OpenGuide();
        }

        private void tb_targetWord_Enter(object sender, EventArgs e)
        {
            TextBoxEnter(tb_targetWord, "원본 내용 중 변경하고 싶은 단어를 입력하세요.");
        }

        private void tb_targetWord_Leave(object sender, EventArgs e)
        {
            TextBoxLeave(tb_targetWord, "원본 내용 중 변경하고 싶은 단어를 입력하세요.");
        }

        private void tb_changeWord_Enter(object sender, EventArgs e)
        {
            TextBoxEnter(tb_changeWord, "좌측 박스에 입력한 단어에서 변경을 원하는 단어를 입력하세요.");
        }

        private void tb_changeWord_Leave(object sender, EventArgs e)
        {
            TextBoxLeave(tb_changeWord, "좌측 박스에 입력한 단어에서 변경을 원하는 단어를 입력하세요.");
        }

        private void tb_beforeSentense_Enter(object sender, EventArgs e)
        {
            TextBoxEnter(tb_beforeSentense, "파일 업로드 또는 입력 / 붙여넣기를 통해 내용을 넣어주세요.");
        }

        private void tb_beforeSentense_Leave(object sender, EventArgs e)
        {
            TextBoxLeave(tb_beforeSentense, "파일 업로드 또는 입력 / 붙여넣기를 통해 내용을 넣어주세요.");
        }
    }
}
