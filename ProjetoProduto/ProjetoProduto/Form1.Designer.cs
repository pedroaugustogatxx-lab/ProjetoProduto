namespace ProjetoProduto
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            txtTitulo = new TextBox();
            btnAdicionar = new Button();
            btnRemover = new Button();
            btnConcluir = new Button();
            btnDesfazer = new Button();
            label1 = new Label();
            lstTarefas = new ListBox();
            SuspendLayout();
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(112, 89);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(253, 23);
            txtTitulo.TabIndex = 0;
            txtTitulo.TextChanged += txtTitulo_TextChanged;
            // 
            // btnAdicionar
            // 
            btnAdicionar.BackColor = Color.Transparent;
            btnAdicionar.BackgroundImageLayout = ImageLayout.Center;
            btnAdicionar.Cursor = Cursors.Hand;
            btnAdicionar.Font = new Font("Stencil", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdicionar.Location = new Point(112, 234);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(90, 23);
            btnAdicionar.TabIndex = 1;
            btnAdicionar.Text = "Adicionar";
            btnAdicionar.UseVisualStyleBackColor = false;
            btnAdicionar.Click += btnAdicionar_Click;
            // 
            // btnRemover
            // 
            btnRemover.Cursor = Cursors.Hand;
            btnRemover.Font = new Font("Stencil", 10F);
            btnRemover.Location = new Point(112, 263);
            btnRemover.Name = "btnRemover";
            btnRemover.Size = new Size(90, 23);
            btnRemover.TabIndex = 2;
            btnRemover.Text = "Remover";
            btnRemover.UseVisualStyleBackColor = true;
            btnRemover.Click += btnRemover_Click;
            // 
            // btnConcluir
            // 
            btnConcluir.Cursor = Cursors.Hand;
            btnConcluir.Font = new Font("Stencil", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnConcluir.Location = new Point(208, 234);
            btnConcluir.Name = "btnConcluir";
            btnConcluir.Size = new Size(82, 23);
            btnConcluir.TabIndex = 3;
            btnConcluir.Text = "Concluir";
            btnConcluir.UseVisualStyleBackColor = true;
            btnConcluir.Click += btnConcluir_Click;
            // 
            // btnDesfazer
            // 
            btnDesfazer.Cursor = Cursors.Hand;
            btnDesfazer.Font = new Font("Stencil", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDesfazer.Location = new Point(208, 263);
            btnDesfazer.Name = "btnDesfazer";
            btnDesfazer.Size = new Size(89, 23);
            btnDesfazer.TabIndex = 4;
            btnDesfazer.Text = "Desfazer";
            btnDesfazer.UseVisualStyleBackColor = true;
            btnDesfazer.Click += btnDesfazer_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Showcard Gothic", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.AliceBlue;
            label1.Location = new Point(157, 32);
            label1.Name = "label1";
            label1.Size = new Size(182, 26);
            label1.TabIndex = 6;
            label1.Text = "Lista de Tarefas";
            // 
            // lstTarefas
            // 
            lstTarefas.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lstTarefas.FormattingEnabled = true;
            lstTarefas.Location = new Point(112, 119);
            lstTarefas.Name = "lstTarefas";
            lstTarefas.Size = new Size(253, 89);
            lstTarefas.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(471, 343);
            Controls.Add(lstTarefas);
            Controls.Add(label1);
            Controls.Add(btnDesfazer);
            Controls.Add(btnConcluir);
            Controls.Add(btnRemover);
            Controls.Add(btnAdicionar);
            Controls.Add(txtTitulo);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtTitulo;
        private Button btnAdicionar;
        private Button btnRemover;
        private Button btnConcluir;
        private Button btnDesfazer;
        private Label label1;
        private ListBox lstTarefas;
    }
}
