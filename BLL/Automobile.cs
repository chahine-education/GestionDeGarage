namespace BLL
{
    public abstract class Automobile
    {
        private int annee;
        private string immatriculation;

        public int Annee
        {
            get { return annee; }
            set { annee = value; }
        }

        public string Immatriculation
        {
            get { return immatriculation; }
            set { immatriculation = value; }
        }

        public Automobile() { }

        public Automobile(string immatriculation, int annee)
        {
            this.immatriculation = immatriculation;
            this.annee = annee;
        }

        public abstract void afficher();

        public override string ToString()
        {
            return immatriculation;
        }
    }
}
