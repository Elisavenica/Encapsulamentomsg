using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulamento
{

    public class Mensagem
    {
        private string textoMensagem;

        public string TextoMensagem
        {
            get { return textoMensagem; }
            set { textoMensagem = value; }
        }

        public void ExibirMensagem()
        {
            Console.WriteLine(textoMensagem);
        }

        public string getTextoMensagem()
        {
            return textoMensagem;
        }
        public void setTextoMensagem(string valor)
        {
            this.TextoMensagem = valor = valor.ToUpper();
                
        }
    }
}

