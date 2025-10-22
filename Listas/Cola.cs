using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Listas
{
    internal class Cola
    {
        public List<string> _elementos;
        public int _inicio;
        public int _capacidadMaxima;

        public Cola(int capacidad)
        {
            _inicio = 0;
            _capacidadMaxima = capacidad;
            _elementos = new List<string>(_capacidadMaxima);
        }

        public void Agregar(string dato)
        {
            if (_elementos.Count >= _capacidadMaxima)
            {
                throw new Exception("Cola llena");
            }

            _elementos.Add(dato);
        }

        public void Eliminar()
        {
            if (_elementos.Count == 0)
            {
                throw new Exception("Cola vacía");
            }

            _elementos.RemoveAt(0);
            // Reorganizamos la lista para mantener los elementos consecutivos
            for (int i = 0; i < _elementos.Count; i++)
            {
                _elementos[i] = _elementos[i];
            }
        }

        public string Imprimir()
        {
            return string.Join(Environment.NewLine, _elementos);
        }
    }
}
