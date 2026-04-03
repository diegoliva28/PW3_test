namespace testing{
    public class Juego{

        private int numero;
        private int intentos;
        private bool termino;
        private String pista;

        public Juego() { 
            Random ran=new Random();
            numero = ran.Next(1,101);
            intentos = 0;
            termino = false;
            pista = "";
        }

        public bool comprobarNumeroEnRango(int myNumber)
        {
            return myNumber > 0 && myNumber < 101;
        }

        public int getNumeroAAdivinar(){
            return numero;
        }

        public void setNumero(int numero){
            this.numero = numero;
        }

        public int getIntentos(){
            return intentos;
        }
        public bool getTermino(){
            return termino;
        }

        public void comprobarNumero(int numeroIntento){
            if (numeroIntento != this.numero){
                intentos=intentos+1;
            }
            else{
                termino=true;
            }
        }

        public void darMensaje(int x){
            int distancia = Math.Abs(x - numero);
            if (distancia < 5){
                pista = "caliente";
            }else 
                if(distancia >=5 && distancia < 20){
                    pista= "tibio";
            }else 
                if(distancia >=20 && distancia < 50){
                    pista= "frio";
             }else 
                if(distancia >=50){
                    pista= "Congelado";
                }
        }

        public String getMensaje(){
            return pista;
        }
    }
}