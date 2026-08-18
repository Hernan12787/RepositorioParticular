

using RegistroMascotas;
using System.Collections.Generic;
using System.Linq;

    public class GestorMascotas
{
        public List<Mascota> Lista { get; } = new List<Mascota>();

        public void Agregar(Mascota m) => Lista.Add(m);

        public void Eliminar(Mascota m) => Lista.Remove(m);

        public void Modificar(Mascota m)
        {
            var existente = Lista.FirstOrDefault(x => x.Id == m.Id);
            if (existente == null) return;

            existente.Nombre = m.Nombre;
            existente.Edad = m.Edad;
            existente.Tipo = m.Tipo;
            existente.Dueno = m.Dueno;
            existente.Raza = m.Raza;
        }
    }
