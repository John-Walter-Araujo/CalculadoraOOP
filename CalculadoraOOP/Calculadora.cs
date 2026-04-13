using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculadoraOOP
{
    internal class Calculadora
    {

        // Vou usar variaveis como private para que elas possam ser acessadas apenas dentro da classe
        // Elas vao guardar o estado interno da calculadora

        private decimal _valorAnterior;
        private string _operacaoAtual;


        // Método para armazenar o primeiro número e a operacao(+, -, *, /)
        public void ArmazenarOperacao(decimal valor, string operacao)
        {
            _valorAnterior = valor;
            _operacaoAtual = operacao;
        }

        //Método que realiza o cálculo baseado na operação armazenada
        public decimal Calcular(decimal valorAtual)
        {
            switch (_operacaoAtual)
            {
                case "+":
                    return valorAtual + _valorAnterior;
                case "-":
                    return valorAtual - _valorAnterior;
                case "X":
                    return valorAtual * _valorAnterior;
                case "÷":
                    return valorAtual / _valorAnterior;

                    // Tratamento de erro se caso o usuario tentar dividir por zero
                    if(valorAtual == 0)
                    {
                        throw new DivideByZeroException("Impossível dividir por zero!");
                    }
                    return valorAtual / _valorAnterior;

                default:

                    // Se não houver operacção, apenas retorna o próprio valor
                    return valorAtual;
            }
        }

        public void Limpar()
        {
            _valorAnterior = 0;
            _operacaoAtual = "";
        }
    }
}
