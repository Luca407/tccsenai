namespace Tcc_01
{
    partial class TelaAluno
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
            menuStrip1 = new MenuStrip();
            perfilToolStripMenuItem = new ToolStripMenuItem();
            programaçãoCurricularToolStripMenuItem = new ToolStripMenuItem();
            suasTarefasToolStripMenuItem = new ToolStripMenuItem();
            notasToolStripMenuItem = new ToolStripMenuItem();
            ocorrênciasToolStripMenuItem = new ToolStripMenuItem();
            configuraçãoToolStripMenuItem = new ToolStripMenuItem();
            temaEscuroToolStripMenuItem = new ToolStripMenuItem();
            tamanhoDaFonteToolStripMenuItem = new ToolStripMenuItem();
            fontePequenaToolStripMenuItem = new ToolStripMenuItem();
            fonteMédiaToolStripMenuItem = new ToolStripMenuItem();
            fonteGradeToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { perfilToolStripMenuItem, programaçãoCurricularToolStripMenuItem, suasTarefasToolStripMenuItem, notasToolStripMenuItem, ocorrênciasToolStripMenuItem, configuraçãoToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // perfilToolStripMenuItem
            // 
            perfilToolStripMenuItem.Name = "perfilToolStripMenuItem";
            perfilToolStripMenuItem.Size = new Size(46, 20);
            perfilToolStripMenuItem.Text = "Perfil";
            // 
            // programaçãoCurricularToolStripMenuItem
            // 
            programaçãoCurricularToolStripMenuItem.Name = "programaçãoCurricularToolStripMenuItem";
            programaçãoCurricularToolStripMenuItem.Size = new Size(145, 20);
            programaçãoCurricularToolStripMenuItem.Text = "Programação Curricular";
            programaçãoCurricularToolStripMenuItem.Click += programaçãoCurricularToolStripMenuItem_Click;
            // 
            // suasTarefasToolStripMenuItem
            // 
            suasTarefasToolStripMenuItem.Name = "suasTarefasToolStripMenuItem";
            suasTarefasToolStripMenuItem.Size = new Size(82, 20);
            suasTarefasToolStripMenuItem.Text = "Suas Tarefas";
            // 
            // notasToolStripMenuItem
            // 
            notasToolStripMenuItem.Name = "notasToolStripMenuItem";
            notasToolStripMenuItem.Size = new Size(50, 20);
            notasToolStripMenuItem.Text = "Notas";
            notasToolStripMenuItem.Click += notasToolStripMenuItem_Click;
            // 
            // ocorrênciasToolStripMenuItem
            // 
            ocorrênciasToolStripMenuItem.Name = "ocorrênciasToolStripMenuItem";
            ocorrênciasToolStripMenuItem.Size = new Size(82, 20);
            ocorrênciasToolStripMenuItem.Text = "Ocorrências";
            // 
            // configuraçãoToolStripMenuItem
            // 
            configuraçãoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { temaEscuroToolStripMenuItem, tamanhoDaFonteToolStripMenuItem });
            configuraçãoToolStripMenuItem.Name = "configuraçãoToolStripMenuItem";
            configuraçãoToolStripMenuItem.Size = new Size(91, 20);
            configuraçãoToolStripMenuItem.Text = "Configuração";
            // 
            // temaEscuroToolStripMenuItem
            // 
            temaEscuroToolStripMenuItem.Name = "temaEscuroToolStripMenuItem";
            temaEscuroToolStripMenuItem.Size = new Size(172, 22);
            temaEscuroToolStripMenuItem.Text = "Tema Escuro";
            // 
            // tamanhoDaFonteToolStripMenuItem
            // 
            tamanhoDaFonteToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { fontePequenaToolStripMenuItem, fonteMédiaToolStripMenuItem, fonteGradeToolStripMenuItem });
            tamanhoDaFonteToolStripMenuItem.Name = "tamanhoDaFonteToolStripMenuItem";
            tamanhoDaFonteToolStripMenuItem.Size = new Size(172, 22);
            tamanhoDaFonteToolStripMenuItem.Text = "Tamanho da Fonte";
            // 
            // fontePequenaToolStripMenuItem
            // 
            fontePequenaToolStripMenuItem.Name = "fontePequenaToolStripMenuItem";
            fontePequenaToolStripMenuItem.Size = new Size(153, 22);
            fontePequenaToolStripMenuItem.Text = "Fonte Pequena";
            // 
            // fonteMédiaToolStripMenuItem
            // 
            fonteMédiaToolStripMenuItem.Name = "fonteMédiaToolStripMenuItem";
            fonteMédiaToolStripMenuItem.Size = new Size(153, 22);
            fonteMédiaToolStripMenuItem.Text = "Fonte Média";
            // 
            // fonteGradeToolStripMenuItem
            // 
            fonteGradeToolStripMenuItem.Name = "fonteGradeToolStripMenuItem";
            fonteGradeToolStripMenuItem.Size = new Size(153, 22);
            fonteGradeToolStripMenuItem.Text = "Fonte Grande";
            // 
            // TelaAluno
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "TelaAluno";
            Text = "TelaAluno";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem perfilToolStripMenuItem;
        private ToolStripMenuItem programaçãoCurricularToolStripMenuItem;
        private ToolStripMenuItem suasTarefasToolStripMenuItem;
        private ToolStripMenuItem notasToolStripMenuItem;
        private ToolStripMenuItem ocorrênciasToolStripMenuItem;
        private ToolStripMenuItem configuraçãoToolStripMenuItem;
        private ToolStripMenuItem temaEscuroToolStripMenuItem;
        private ToolStripMenuItem tamanhoDaFonteToolStripMenuItem;
        private ToolStripMenuItem fontePequenaToolStripMenuItem;
        private ToolStripMenuItem fonteMédiaToolStripMenuItem;
        private ToolStripMenuItem fonteGradeToolStripMenuItem;
    }
}