namespace HNI_TPmoyennes
{
    class Classe
    {
        public string nomClasse { get; set;}
        public List<Eleve> eleves;
        public List<string> matieres;

        public Classe(string nom)
        {
            this.nomClasse = nom;
            this.eleves = new List<Eleve>();
            this.matieres = new List<string>();
        }

        public void ajouterEleve(string prenom, string nom)
        {
            eleves.Add(new Eleve(prenom, nom));
        }
         
        public void ajouterMatiere(string matiere)
        {
            matieres.Add(matiere);
        }

        public float moyenneGeneral()
        {
            float sum = 0;
            int count = 0;
            double moyenne = 0;

            foreach( Eleve eleve in eleves) 
            {
                sum += eleve.moyenneGeneral();
                count += 1;
            }

            moyenne = sum / count;

            return (float)Math.Round(moyenne,2);
        }

        public float moyenneMatiere(int index)
        {
            float sum = 0;
            int count = 0;
            double moyenne = 0;

            foreach ( Eleve eleve in eleves)
            {
                sum += eleve.moyenneMatiere(index);
                count += 1;
            }

            moyenne = sum / count;

            return (float)Math.Round(moyenne,2);
        }
    }
}