using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _001_ReplaceWords
{
    public partial class Form1 : Form
    {
        public void Initialize()
        {
            // Initialization code here

            tb_targetWord.Text = "원본 내용 중 변경하고 싶은 단어를 입력하세요.";
            tb_changeWord.Text = "좌측 박스에 입력한 단어에서 변경을 원하는 단어를 입력하세요.";
            tb_beforeSentense.Text = "파일 업로드 또는 입력 / 붙여넣기를 통해 내용을 넣어주세요.";

            tb_afterSentense.Enabled = false;
            
        }

        #region 파일 업로드
        public void UploadFile()
        {
            using (OpenFileDialog openFile = new OpenFileDialog())
            {
                openFile.Title = "텍스트 파일 선택";
                openFile.Filter = "텍스트 파일 (*.txt)|*.txt";
                openFile.FilterIndex = 1;
                openFile.RestoreDirectory = true;
                openFile.CheckFileExists = true;
                openFile.CheckPathExists = true;

                if (openFile.ShowDialog() == DialogResult.OK)
                {
                    var filePath = openFile.FileName;
                    try
                    {   
                        string content = System.IO.File.ReadAllText(filePath, Encoding.UTF8);
                        tb_beforeSentense.Text = content;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("파일을 읽는 중 오류가 발생했습니다.\n\n" + ex.Message,
                            "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        #endregion

        #region 변환
        public void ChangeWord()
        {
            string result = string.Empty;

            try
            {
                if (tb_beforeSentense.Text.Trim().Equals(string.Empty) ||
                    tb_beforeSentense.Text.Equals("파일 업로드 또는 입력 / 붙여넣기를 통해 내용을 넣어주세요."))
                {
                    MessageBox.Show("내용 먼저 추가 해주세요.");
                    tb_beforeSentense.Focus();
                    return;
                }

                if (tb_targetWord.Text.Trim().Equals(string.Empty) ||
                    tb_targetWord.Text.Equals("원본 내용 중 변경하고 싶은 단어를 입력하세요."))
                {
                    MessageBox.Show("내용 먼저 추가 해주세요.");
                    tb_targetWord.Focus();
                    return;
                }

                if (tb_changeWord.Text.Trim().Equals(string.Empty) ||
                    tb_changeWord.Text.Equals("좌측 박스에 입력한 단어에서 변경을 원하는 단어를 입력하세요."))
                {
                    MessageBox.Show("내용 먼저 추가 해주세요.");
                    tb_changeWord.Focus();
                    return;
                }

                result = tb_beforeSentense.Text.Replace(tb_targetWord.Text, tb_changeWord.Text);
                tb_afterSentense.Text = result;
            }
            catch(Exception ex)
            {
                MessageBox.Show("변환 중 오류 발생하였습니다. => Exception : " + ex.ToString());
            }
        }
        #endregion

        #region 바탕화면 저장
        public void SaveToDesktop(TextBox textBox)
        {
            if (!string.IsNullOrEmpty(textBox.Text))
            {
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string filePath = System.IO.Path.Combine(desktopPath, @"ReplaceWords_" + DateTime.Now.ToString("yyMMddHHmmss") + ".txt");
                System.IO.File.WriteAllText(filePath, textBox.Text, Encoding.UTF8);
                MessageBox.Show("바탕화면에 저장되었습니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("저장할 내용이 없습니다.", "경고", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        #endregion

        #region 복사
        public void CopyToClipboard(TextBox textBox)
        {
            if (!string.IsNullOrEmpty(textBox.Text))
            {
                Clipboard.SetText(textBox.Text);
                MessageBox.Show("복사되었습니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("복사할 내용이 없습니다.", "경고", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        #endregion

        #region 가이드 열기
        public void OpenGuide()
        {
            Guide guide = new Guide();
            guide.Show();
        }
        #endregion

        #region TextBoxEnter
        public void TextBoxEnter(TextBox textbox, string text)
        {
            try
            {
                if (textbox.Text.Equals(text)) { textbox.Text = string.Empty; }
            }
            catch { }
        }
        #endregion

        #region TextBoxLeave
        public void TextBoxLeave(TextBox textbox, string text)
        {
            try
            {
                if (textbox.Text.Trim().Equals(string.Empty)) { textbox.Text = text; }
            }
            catch { }
        }
        #endregion
    }
}
