using System;

namespace Proiect2026
{
    // interfata pentru evaluare
    public interface ievaluabil
    {
        bool verificarespuns(int indexales);
    }

    // exceptie custom pentru joc
    public class quizexception : Exception
    {
        public quizexception(string mesaj) : base(mesaj) { }
    }

    [Serializable]
    public abstract class intrebare : ievaluabil
    {
        public string textintrebare { get; set; }
        public int nivel { get; set; }

        protected intrebare(string text, int dificultate)
        {
            textintrebare = text;
            nivel = dificultate;
        }

        // metoda abstracta pentru polimorfism
        public abstract bool verificarespuns(int indexales);
    }

    [Serializable]
    public class intrebaregrila : intrebare
    {
        // vector pentru variantele de raspuns
        public string[] variante { get; set; }
        public int indexcorect { get; set; }

        public intrebaregrila(string text, int nivel, string[] v, int c) : base(text, nivel)
        {
            variante = v;
            indexcorect = c;
        }

        // implementare verificare cu tratare exceptie
        public override bool verificarespuns(int indexales)
        {
            if (indexales < 0) throw new quizexception("nu ai selectat nimic");
            return indexales == indexcorect;
        }
    }
}