using System;

namespace HNI_TPmoyennes
{
    class Eleve  
    {
        public string nom { get; set; }
        public string prenom { get; set; }

        public List<Note> notes;
         
        public Eleve(string prenom, string nom)
        {
            this.nom = nom;
            this.prenom = prenom;
            this.notes = new List<Note>();
        }


        public void ajouterNote(Note note)
        {
            notes.Add(note);
        }




        public float moyenneGeneral()
        {
            float sum = 0;
            double moyenne = 0;

            foreach (Note note in notes)
            {
                sum += note.note;
            }

            try
            {
                moyenne = sum / notes.Count;
            }
            catch
            {
                Console.WriteLine("Count in Eleve moy gen is equal to zero");
            }

            return (float)Math.Round(moyenne,2);
        }

        public float moyenneMatiere(int index)
        {
            float sum = 0;
            int count = 0;
            double moyenne = 0;

            foreach (Note note in notes)
            {
              

                if (note.matiere == index)
                {
                    sum += note.note;
                    count += 1;
                }
            }

            try
            {
                moyenne = sum / count;
            }
            catch
            {
                Console.WriteLine("Count in Eleve moy mat is equal to zero");
            }
            return (float)Math.Round(moyenne,2);
        }
    }
}