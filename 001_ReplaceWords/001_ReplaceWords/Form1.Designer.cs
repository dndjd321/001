namespace _001_ReplaceWords
{
    partial class Form1
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.tb_beforeSentense = new System.Windows.Forms.TextBox();
            this.tb_afterSentense = new System.Windows.Forms.TextBox();
            this.btn_replace = new System.Windows.Forms.Button();
            this.btn_uploadFile = new System.Windows.Forms.Button();
            this.tb_targetWord = new System.Windows.Forms.TextBox();
            this.tb_changeWord = new System.Windows.Forms.TextBox();
            this.btn_guide = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.btn_copy = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // tb_beforeSentense
            // 
            this.tb_beforeSentense.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_beforeSentense.Location = new System.Drawing.Point(12, 48);
            this.tb_beforeSentense.Multiline = true;
            this.tb_beforeSentense.Name = "tb_beforeSentense";
            this.tb_beforeSentense.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tb_beforeSentense.Size = new System.Drawing.Size(289, 300);
            this.tb_beforeSentense.TabIndex = 1;
            this.tb_beforeSentense.Enter += new System.EventHandler(this.tb_beforeSentense_Enter);
            this.tb_beforeSentense.Leave += new System.EventHandler(this.tb_beforeSentense_Leave);
            // 
            // tb_afterSentense
            // 
            this.tb_afterSentense.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_afterSentense.Location = new System.Drawing.Point(418, 48);
            this.tb_afterSentense.Multiline = true;
            this.tb_afterSentense.Name = "tb_afterSentense";
            this.tb_afterSentense.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tb_afterSentense.Size = new System.Drawing.Size(300, 300);
            this.tb_afterSentense.TabIndex = 1;
            // 
            // btn_replace
            // 
            this.btn_replace.Location = new System.Drawing.Point(307, 89);
            this.btn_replace.Name = "btn_replace";
            this.btn_replace.Size = new System.Drawing.Size(105, 35);
            this.btn_replace.TabIndex = 2;
            this.btn_replace.Text = "변환";
            this.btn_replace.UseVisualStyleBackColor = true;
            this.btn_replace.Click += new System.EventHandler(this.btn_replace_Click);
            // 
            // btn_uploadFile
            // 
            this.btn_uploadFile.Location = new System.Drawing.Point(307, 48);
            this.btn_uploadFile.Name = "btn_uploadFile";
            this.btn_uploadFile.Size = new System.Drawing.Size(105, 35);
            this.btn_uploadFile.TabIndex = 3;
            this.btn_uploadFile.Text = "<- 파일 업로드";
            this.btn_uploadFile.UseVisualStyleBackColor = true;
            this.btn_uploadFile.Click += new System.EventHandler(this.btn_uploadFile_Click);
            // 
            // tb_targetWord
            // 
            this.tb_targetWord.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_targetWord.Location = new System.Drawing.Point(12, 21);
            this.tb_targetWord.Name = "tb_targetWord";
            this.tb_targetWord.Size = new System.Drawing.Size(272, 21);
            this.tb_targetWord.TabIndex = 4;
            this.tb_targetWord.Enter += new System.EventHandler(this.tb_targetWord_Enter);
            this.tb_targetWord.Leave += new System.EventHandler(this.tb_targetWord_Leave);
            // 
            // tb_changeWord
            // 
            this.tb_changeWord.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_changeWord.Location = new System.Drawing.Point(418, 21);
            this.tb_changeWord.Name = "tb_changeWord";
            this.tb_changeWord.Size = new System.Drawing.Size(283, 21);
            this.tb_changeWord.TabIndex = 5;
            this.tb_changeWord.Enter += new System.EventHandler(this.tb_changeWord_Enter);
            this.tb_changeWord.Leave += new System.EventHandler(this.tb_changeWord_Leave);
            // 
            // btn_guide
            // 
            this.btn_guide.Location = new System.Drawing.Point(307, 212);
            this.btn_guide.Name = "btn_guide";
            this.btn_guide.Size = new System.Drawing.Size(105, 35);
            this.btn_guide.TabIndex = 0;
            this.btn_guide.Text = "사용법 가이드";
            this.btn_guide.UseVisualStyleBackColor = true;
            this.btn_guide.Click += new System.EventHandler(this.btn_guide_Click);
            // 
            // btn_save
            // 
            this.btn_save.Location = new System.Drawing.Point(307, 130);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(105, 35);
            this.btn_save.TabIndex = 8;
            this.btn_save.Text = "바탕화면저장 ->";
            this.btn_save.UseVisualStyleBackColor = true;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // btn_copy
            // 
            this.btn_copy.Location = new System.Drawing.Point(307, 171);
            this.btn_copy.Name = "btn_copy";
            this.btn_copy.Size = new System.Drawing.Size(105, 35);
            this.btn_copy.TabIndex = 7;
            this.btn_copy.Text = "복사 ->";
            this.btn_copy.UseVisualStyleBackColor = true;
            this.btn_copy.Click += new System.EventHandler(this.btn_copy_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(730, 361);
            this.Controls.Add(this.btn_save);
            this.Controls.Add(this.btn_copy);
            this.Controls.Add(this.btn_guide);
            this.Controls.Add(this.tb_changeWord);
            this.Controls.Add(this.tb_targetWord);
            this.Controls.Add(this.btn_uploadFile);
            this.Controls.Add(this.btn_replace);
            this.Controls.Add(this.tb_afterSentense);
            this.Controls.Add(this.tb_beforeSentense);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ReplaceWords";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tb_beforeSentense;
        private System.Windows.Forms.TextBox tb_afterSentense;
        private System.Windows.Forms.Button btn_replace;
        private System.Windows.Forms.Button btn_uploadFile;
        private System.Windows.Forms.TextBox tb_targetWord;
        private System.Windows.Forms.TextBox tb_changeWord;
        private System.Windows.Forms.Button btn_guide;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Button btn_copy;
    }
}

