namespace BLL
{
    public class Voiture : Automobile
    {
        private string couleur;
        private string marque;
        private string typeV;

        public string Couleur
        {
            get { return couleur; }
            set { couleur = value; }
        }

        public string Marque
        {
            get { return marque; }
            set { marque = value; }
        }

        public string TypeV
        {
            get { return typeV; }
            set { typeV = value; }
        }

        public Voiture() { }

        public Voiture(string immatriculation, int annee, string couleur, string marque, string typeV)
            : base(immatriculation, annee)
        {
            this.couleur = couleur;
            this.marque = marque;
            this.typeV = typeV;
        }

        public override void afficher()
        {
            Console.WriteLine($"Voiture - Immat: {Immatriculation}, Année: {Annee}, Couleur: {couleur}, Marque: {marque}, Type: {typeV}");
        }

        public override string ToString()
        {
            return Immatriculation;
        }
    }
}
