using System;

namespace ProjetoProduto
{
    // Representa uma tarefa simples
    public class Tarefa
    {
        public string Titulo { get; }
        public bool Concluida { get; private set; }

        public Tarefa(string titulo)
        {
            if (string.IsNullOrWhiteSpace(titulo))
                throw new ArgumentException("Título não pode ser vazio.");

            Titulo = titulo.Trim();
            Concluida = false;
        }

        public void Concluir()
        {
            Concluida = true;
        }

        // Como o ListBox vai exibir o item
        public override string ToString()
        {
            return Concluida ? $"✅ {Titulo}" : $"📝 {Titulo}";
        }
    }
}
