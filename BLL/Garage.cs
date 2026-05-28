namespace BLL
{
    public class Garage
    {
        private string adresse;
        private List<Automobile> autos;

        public string Adresse
        {
            get { return adresse; }
            set { adresse = value; }
        }

        public Garage()
        {
            autos = new List<Automobile>();
        }

        public Garage(string adresse)
        {
            this.adresse = adresse;
            autos = new List<Automobile>();
        }

        public void addAuto(Automobile auto)
        {
            autos.Add(auto);
        }

        public void afficherAutomobiles()
        {
            foreach (var auto in autos)
                auto.afficher();
        }

        public void deleteAuto(int index)
        {
            if (index >= 0 && index < autos.Count)
                autos.RemoveAt(index);
        }

        public Automobile getAuto(int index)
        {
            if (index >= 0 && index < autos.Count)
                return autos[index];
            return null;
        }

        public int getIndexAuto(Automobile auto)
        {
            return autos.IndexOf(auto);
        }

        public void updateAuto(int index, Automobile auto)
        {
            if (index >= 0 && index < autos.Count)
                autos[index] = auto;
        }

        public List<Automobile> GetAutos()
        {
            return autos;
        }
    }
}
