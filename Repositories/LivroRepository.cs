using Chapther.WebApi.Contexts;
using Chapther.WebApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Chapther.WebApi.Repositories
{
    public class LivroRepository
    {
        private readonly ChaptherContext _context;
        public LivroRepository(ChaptherContext context)
        {
            _context = context;
        }
        public List<Livro> Listar()
        {
            return _context.Livros.ToList();
        }
    }
}