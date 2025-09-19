namespace espacioClases{
    public class Clase
    {
        private int variable1;
        private int variable2;

        public void MostrarMensaje(int variable)
        {
            Console.WriteLine("se mando un entero");
        }
        public void MostrarMensaje(string variable)
        {
            Console.WriteLine("se mando un string");
        }
        public void MostrarMensaje(Char variable)
        {
            Console.WriteLine("se mando un char");
        }
        public void MostrarMensaje(float variable)
        {
            Console.WriteLine("se mando un float");
        }
    }
}