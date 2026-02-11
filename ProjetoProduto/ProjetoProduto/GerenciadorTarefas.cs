using ProjetoProduto;
using System;
using System.Collections.Generic;

namespace ProjetoProduto
{
    // Tipo de ação para desfazer (Undo)
    public enum TipoAcao
    {
        Adicionar,
        Remover,
        Concluir
    }

    // Registro de ação para empilhar no histórico (Stack)
    public class Acao
    {
        public TipoAcao Tipo { get; }
        public Tarefa Tarefa { get; }
        public int Indice { get; } // onde estava na lista (para recolocar)

        public Acao(TipoAcao tipo, Tarefa tarefa, int indice)
        {
            Tipo = tipo;
            Tarefa = tarefa;
            Indice = indice;
        }
    }

    public class GerenciadorTarefas
    {
        // LISTA: fácil de consultar, listar, remover por índice, etc.
        private readonly List<Tarefa> _tarefas = new List<Tarefa>();

        // PILHA: Undo (LIFO) -> desfaz sempre a última ação
        private readonly Stack<Acao> _historico = new Stack<Acao>();

        public IReadOnlyList<Tarefa> Tarefas => _tarefas;

        public void Adicionar(string titulo)
        {
            var tarefa = new Tarefa(titulo);
            _tarefas.Add(tarefa);

            // Para desfazer, basta remover a última adicionada
            _historico.Push(new Acao(TipoAcao.Adicionar, tarefa, _tarefas.Count - 1));
        }

        public void Remover(int indice)
        {
            if (indice < 0 || indice >= _tarefas.Count)
                throw new ArgumentOutOfRangeException(nameof(indice));

            var tarefa = _tarefas[indice];
            _tarefas.RemoveAt(indice);

            // Para desfazer, recolocamos na mesma posição
            _historico.Push(new Acao(TipoAcao.Remover, tarefa, indice));
        }

        public void Concluir(int indice)
        {
            if (indice < 0 || indice >= _tarefas.Count)
                throw new ArgumentOutOfRangeException(nameof(indice));

            var tarefa = _tarefas[indice];
            if (tarefa.Concluida) return; // já concluída, não faz nada

            tarefa.Concluir();

            // Para desfazer "Concluir", guardamos a tarefa e o índice
            _historico.Push(new Acao(TipoAcao.Concluir, tarefa, indice));
        }

        public bool Desfazer()
        {
            if (_historico.Count == 0) return false;

            var acao = _historico.Pop();

            switch (acao.Tipo)
            {
                case TipoAcao.Adicionar:
                    // desfazer adicionar = remover a tarefa (se ainda existir)
                    _tarefas.Remove(acao.Tarefa);
                    break;

                case TipoAcao.Remover:
                    // desfazer remover = inserir de volta no índice original
                    if (acao.Indice < 0 || acao.Indice > _tarefas.Count)
                        _tarefas.Add(acao.Tarefa);
                    else
                        _tarefas.Insert(acao.Indice, acao.Tarefa);
                    break;

                case TipoAcao.Concluir:
                    // desfazer concluir = voltar Concluida para false
                    // Como a propriedade é private set, fazemos via reflexão simples?
                    // Melhor: recriar uma tarefa equivalente não concluída.
                    // Mantemos o título e substituímos na lista.
                    var nova = new Tarefa(acao.Tarefa.Titulo);
                    _tarefas[acao.Indice] = nova;
                    break;
            }

            return true;
        }
    }
}
