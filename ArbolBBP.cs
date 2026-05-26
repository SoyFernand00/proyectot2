using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto
{
    internal class ArbolBBP

    {
        private NodoP Primero { get; set; }

        public ArbolBBP()
        {
            Primero = null;

        }

        public void Agrega(Empleado empleado)
        {
            if (empleado == null)
            {
                return;
            }

            NodoP nuevo = new NodoP(empleado);

            if (Primero == null)
            {
                Primero = nuevo;
                return;
            }

            NodoP actual = Primero;
            while (true)
            {
                
                if (empleado.codigo < actual.Valor.codigo)
                {
                    if (actual.Izqu == null)
                    {
                        actual.Izqu = nuevo;
                        break;
                    }
                    actual = actual.Izqu;
                }
                else
                {
                   
                    if (actual.Dere == null)
                    {
                        actual.Dere = nuevo;
                        break;
                    }
                    actual = actual.Dere;
                }
            }
        }
        public void MuestraInCodigo()
        {
            if (Primero == null)
            {
                Console.WriteLine("Árbol vacío.");
                return;
            }

            InOrden(Primero);
        }

        private void InOrden(NodoP nodo)
        {
            if (nodo == null) return;
            InOrden(nodo.Izqu);
            Console.WriteLine(nodo.Valor);
            InOrden(nodo.Dere);
        }
        public void MuestraPosAntiguedad()
        {
            if (Primero == null)
            {
                Console.WriteLine("Árbol vacío.");
                return;
            }

            NodoP raizAnt = null;

            void Recolecta(NodoP n)
            {
                if (n == null) return;
                raizAnt = InsertPorAntiguedad(raizAnt, n.Valor);
                Recolecta(n.Izqu);
                Recolecta(n.Dere);
            }

            Recolecta(Primero);

            PostOrden(raizAnt);
        }

        private NodoP InsertPorAntiguedad(NodoP raiz, Empleado emp)
        {
            if (raiz == null) return new NodoP(new Empleado(emp.codigo, emp.nombre, emp.antiguedad));
            if (emp.antiguedad < raiz.Valor.antiguedad)
            {
                raiz.Izqu = InsertPorAntiguedad(raiz.Izqu, emp);
            }
            else
            {

                raiz.Dere = InsertPorAntiguedad(raiz.Dere, emp);
            }
            return raiz;
        }

        private void PostOrden(NodoP nodo)
        {
            if (nodo == null) return;
            PostOrden(nodo.Izqu);
            PostOrden(nodo.Dere);
            Console.WriteLine(nodo.Valor);
        }


        public int MayoresA(int antiguedad)
        {
            return CuentaMayores(Primero, antiguedad);
        }

        private int CuentaMayores(NodoP nodo, int antig)
        {
            if (nodo == null) return 0;
            int cuenta = nodo.Valor.antiguedad > antig ? 1 : 0;
            cuenta += CuentaMayores(nodo.Izqu, antig);
            cuenta += CuentaMayores(nodo.Dere, antig);
            return cuenta;
        }


        public string Penultimo()
        {
            if (Primero == null)
            {
                return "Árbol vacío.";
            }

            NodoP padre = null;
            NodoP actual = Primero;
            while (actual.Dere != null)
            {
                padre = actual;
                actual = actual.Dere;
            }

          
            if (actual.Izqu != null)
            {
                NodoP pred = actual.Izqu;
                while (pred.Dere != null)
                {
                    pred = pred.Dere;
                }
                return pred.Valor.ToString() ?? "El Penúltimo lugar vacío";
            }


            if (padre != null)
            {
                return padre.Valor.ToString() ?? "El Penúltimo lugar vacío";
            }

            return "No existe ";
        }

    }
}
