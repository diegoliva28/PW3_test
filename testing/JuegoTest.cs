namespace testing{
    public class JuegoTest{
        [Fact]
        public void queElJuegoMeDeUnNumeroDel1Al101(){
            Juego game = new Juego();

            int numero = game.getNumeroAAdivinar();
            Assert.InRange(numero,1, 101);
        }

        [Fact]
        public void queEnCasoDeDarUnNumeroFueraDelLimiteDeFalse(){
            Juego game = new Juego();
            bool resultado = game.comprobarNumeroEnRango(0);

            Assert.False(resultado);
        }

        [Fact]
        public void queEnCasoDeDarUnNumeroDentroDelLimiteDeTrue(){
            Juego game = new Juego();
            bool resultado = game.comprobarNumeroEnRango(1);

            Assert.True(resultado);
        }

        [Fact]
        public void noPegarleAlNumeroMeSumeUnIntento(){
            Juego game = new Juego();
            game.setNumero(2);

            game.comprobarNumero(3);

            Assert.Equal(2, game.getNumeroAAdivinar());
            Assert.Equal(1, game.getIntentos());    
        }

        [Fact]
        public void queAlPegarleTermineElJuego(){
            Juego game = new Juego();
            game.setNumero(2);

            game.comprobarNumero(2);

            Assert.True(game.getTermino());
        }
        [Fact]
        public void queAlDarUnNumeroConUnaDistanciaMenorA5MeIndiqueCaliente(){
            Juego game = new Juego();
            game.setNumero(3);

            int intento = 6;
            game.darMensaje(intento);

            Assert.Equal("caliente",game.getMensaje());
        }
        [Fact]
        public void queAlDarUnNumeroConUnaDistanciaMenorA20YMayorA5MeIndiqueTibio(){
            Juego game = new Juego();
            game.setNumero(15);

            int intento = 8;
            game.darMensaje(intento);

            Assert.Equal("tibio",game.getMensaje());
        }
        [Fact]
        public void queAlDarUnNumeroConUnaDistanciaMenorA50YMayorA20MeIndiqueFrio(){
            Juego game = new Juego();
            game.setNumero(3);

            int intento = 23;
            game.darMensaje(intento);

            Assert.Equal("frio",game.getMensaje());
        }
        [Fact]
        public void queAlDarUnNumeroConUnaDistanciaMayorA50MeIndiqueCaliente(){
            Juego game = new Juego();
            game.setNumero(3);

            int intento = 53;
            game.darMensaje(intento);

            Assert.Equal("Congelado",game.getMensaje());
        }
    }
}
