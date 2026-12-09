using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace Projeto
{
    public class LivroRepositorio
    {
        public string Caminho
        {
            get { return caminho; }
        }
        // O arquivo fica na mesma pasta do .exe (bin\Debug)
        private readonly string caminho =
            Path.Combine(Application.StartupPath, "livros.xml");

        public List<Livro> Carregar()
        {
            if (!File.Exists(caminho))
                return new List<Livro>();

            var serializer = new XmlSerializer(typeof(List<Livro>));
            using (var fs = new FileStream(caminho, FileMode.Open))
            {
                return (List<Livro>)serializer.Deserialize(fs);
            }
        }

        private void Gravar(List<Livro> lista)
        {
            var serializer = new XmlSerializer(typeof(List<Livro>));
            using (var fs = new FileStream(caminho, FileMode.Create))
            {
                serializer.Serialize(fs, lista);
            }
        }

        public Livro Buscar(int codigo)
        {
            return Carregar().FirstOrDefault(l => l.Codigo == codigo);
        }

        // Se o código já existe, substitui (edição); senão, adiciona
        public void Salvar(Livro livro)
        {
            var lista = Carregar();
            var existente = lista.FirstOrDefault(l => l.Codigo == livro.Codigo);
            if (existente != null)
                lista.Remove(existente);

            lista.Add(livro);
            Gravar(lista.OrderBy(l => l.Codigo).ToList());
        }

        public bool Excluir(int codigo)
        {
            var lista = Carregar();
            var existente = lista.FirstOrDefault(l => l.Codigo == codigo);
            if (existente == null)
                return false;

            lista.Remove(existente);
            Gravar(lista);
            return true;
        }
    }
}