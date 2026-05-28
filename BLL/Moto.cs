namespace BLL
{
    public class Moto : Automobile
    {
        private int cylindre;
        private int vitesseMax;

        public int Cylindre
        {
            get { return cylindre; }
            set { cylindre = value; }
        }

        public int VitesseMax
        {
            get { return vitesseMax; }
            set { vitesseMax = value; }
        }

        public Moto() { }

        public Moto(string immatriculation, int annee, int cylindre, int vitesseMax)
            : base(immatriculation, annee)
        {
            this.cylindre = cylindre;
            this.vitesseMax = vitesseMax;
        }

        public override void afficher()
        {
            Console.WriteLine($"Moto - Immat: {Immatriculation}, Année: {Annee}, Cylindre: {cylindre}, VitesseMax: {vitesseMax}");
        }

        public override string ToString()
        {
            return Immatriculation;
        }
    }
}
