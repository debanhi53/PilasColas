using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Listas
{
    internal class Pila
    {
        public List<string> _elementos;
        public int _tope;

        public Pila(int capacidadInicial)
        {
            _elementos = new List<string>(capacidadInicial);
            _tope = 0;
        }

        public void Agregar(string dato)
        {
            if (_tope >= _elementos.Capacity)
            {
                throw new Exception("No hay espacio");
            }

            _elementos.Add(dato);
            _tope++;
        }

        public string Imprimir()
        {
            StringBuilder resultado = new StringBuilder();

            for (int i = 0; i < _tope; i++)
            {
                resultado.AppendLine(_elementos[i]);
            }

            return resultado.ToString();
        }

        public void Eliminar()
        {
            if (_tope <= 0)
            {
                throw new Exception("No hay elementos");
            }

            _elementos.RemoveAt(--_tope);
        }
    }
}
