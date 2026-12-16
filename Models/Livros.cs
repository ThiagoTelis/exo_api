using System; 
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Chapther.WebApi.Models
{
    public class Livro
    {
        public int Id { get; set; }
        public String Titulo { get; set; }
        public int QuantidadePaginas { get; set; }public bool Disponivel { get; set; }
        
    }
}