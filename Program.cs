try
{
    // Menú principal
    Console.WriteLine("\n1. Iniciar la aventura");
    Console.WriteLine("2. Ver instrucciones");
    Console.WriteLine("3. Salir");
    Console.Write("Seleccione una opción: ");
    int opcMenu = Convert.ToInt32(Console.ReadLine());

    switch (opcMenu)
    {
        case 1: // Inicia la aventura
            Console.Write("\nCreate un nombre de usuario: ");
            string username = Console.ReadLine() ?? "";

            // 4 Condiciones de tipo IF para la creación del usuario
            if (username.Length != 8)
            {
                Console.WriteLine("\tDebe tener exactamente 8 caracteres.");
                Console.WriteLine("");
                return;
            }
            if (!username.Any(char.IsDigit))
            {
                Console.WriteLine("\tDebe incluir al menos un número.");
                Console.WriteLine("");
                return;
            }
            if (!username.Any(char.IsLetter))
            {
                Console.WriteLine("\tDebe incluir al menos una letra.");
                Console.WriteLine("");
                return;
            }
            if (username.Contains(" "))
            {
                Console.WriteLine("\tNo debe contener espacios.");
                Console.WriteLine("");
                return;
            }

            // Comienzo de la crónica del partido
            Console.WriteLine("\nEl arbitro ha agregado 5 minutos. La selección mexicana tiene sometida a la albiceleste en su medio campo.");
            Console.WriteLine("Después de un contrataque letal de Arentina, el portero Guillermo Ochoa realiza una estupenda atajada, se levanta y toma el balón.");
            Console.WriteLine("\n¿Qué debería hacer?");
            Console.WriteLine("1. Jugar en corto");
            Console.WriteLine("2. Despejar esférico");
            Console.Write("Seleccione una opción: ");
            int salidaDelArquero = Convert.ToInt32(Console.ReadLine());

            // 1. IF-ELSE IF
            if (salidaDelArquero == 1)
            {
                Console.WriteLine("\tBuena desición: México podrá salir con balón controlado.");
                Console.WriteLine("\n¿A qué compañero debería el arquero darle el pase?");
                Console.WriteLine("1. Jorge Sánchez");
                Console.WriteLine("2. Gilberto Mora");
                Console.Write("Seleccione una opción: ");
                int construccionDelaJugada = Convert.ToInt32(Console.ReadLine());

                // 2. IF-ELSE IF
                if (construccionDelaJugada == 1)
                {   
                    // La sentencia Console.ReadKey() pausa el sistema
                    Console.WriteLine("\tMala decisión: El defensor Jorge Sánchez, al estar tremendamente fatigado, resbala");
                    Console.ReadKey();
                    Console.WriteLine("\ty recupera el balón el delantero argentino Julián Álvarez,");
                    Console.ReadKey();
                    Console.WriteLine("\tel cual le manda pase a Lionel Messi, que mete un zurdazo letal a la escuadra");
                    Console.ReadKey();
                    Console.WriteLine("\ty liquida a Memo Ochoa.");
                    Console.ReadKey();
                    Console.WriteLine("\tArgentina se impone a México y consigue el boleto a la siguiente ronda.");
                    Console.ReadKey();
                    Console.WriteLine("\t--GAME OVER---");
                    Console.WriteLine("");
                    Console.ReadKey();
                }
                else if (construccionDelaJugada == 2)
                {
                    Console.WriteLine("\tBuena decisión: El mediocampista que acaba de ingresar Guilberto Mora conduce el balón desde la zona de abajo");
                    Console.ReadKey();
                    Console.WriteLine("\ty le hace un caño a Alexis McAllister.");
                    Console.ReadKey();
                    Console.WriteLine("\tGilberto Mora cruza la media cancha, le manda un pase de tres dedos al Chucky Lozano.");
                    Console.ReadKey();
                    Console.WriteLine("\tEl Chucky Lozano, mete un mal centro, el cual es despejado por la defensiva Argentina.");
                    Console.ReadKey();
                    Console.WriteLine("\tEl delantero argentino Thiago Almada baja el balón y lo conduce.");
                    Console.ReadKey();
                    Console.WriteLine("\tEl volante izquierdo mexicano Edson Álvarez que tiene tarjeta amarilla, persigue a Thiago Almada en búsqueda del esférico.");
                    Console.ReadKey();
                    Console.WriteLine("\n¿Qué debería hacer Edson?");
                    Console.WriteLine("1. Dejar que otro compañero le quite el balón al rival");
                    Console.WriteLine("2. Quitarle él mismo el balón");
                    Console.Write("Seleccione una opción: ");
                    int recuperacionDeBalon = Convert.ToInt32(Console.ReadLine());

                    // 3. IF-ELSE IF
                    if (recuperacionDeBalon == 1)
                    {
                        Console.WriteLine("\tBuena decisión: Al estar condicionado Edson, lo mejor es que otro mediocampista lo apoye en la recuperación.");
                        Console.ReadKey();
                        Console.WriteLine("\tMarcel Ruíz, barre limpiamente a Thiago Almada,");
                        Console.ReadKey();
                        Console.WriteLine("\tfiltra un pase hacia Raúl Jiménez, que está en borde del área.");
                        Console.ReadKey();
                        Console.WriteLine("\tSin embargo, hay dos centrales argentinos forcejeando con él.");
                        Console.ReadKey();
                        Console.WriteLine("\n¿Qué debería hacer?");
                        Console.WriteLine("1. Realizar un disparo potente hacia la portería contraria");
                        Console.WriteLine("2. Dar pase a su compañero Santiago Gímenez para que lo apoye");
                        Console.Write("Seleccione una opción: ");
                        int accion = Convert.ToInt32(Console.ReadLine());

                        // 4. IF-ELSE IF
                        if (accion == 1)
                        {
                            Console.WriteLine("\tMala decisión: Al estar Raúl Jiménez tan incómodo, su disparo se va muy desviado de la portería,");
                            Console.ReadKey();
                            Console.WriteLine("\tlo que provoca una pérdida de tiempo en el saque del arquero argentino");
                            Console.ReadKey();
                            Console.WriteLine("\ty marca la última oportunidad que tenía México.");
                            Console.ReadKey();
                            Console.WriteLine("\tEl tiempo se consume y Argentina gana la serie, dejando fuera a la selección mexicana por tercera ocasión.");
                            Console.WriteLine("\t---GAME OVER---");
                            Console.WriteLine("");
                            Console.ReadKey();
                        }
                        else if (accion == 2)
                        {
                            Console.WriteLine("\tBuena decisión: Santigo Giménez retiene el esférico, conduce un par de metros");
                            Console.ReadKey();
                            Console.WriteLine("\tA su alrededor, observa dentro del área al defensor central Johan Vázquez,");
                            Console.ReadKey();
                            Console.WriteLine("\tcuya estatura le otorga una clara ventaja en el juego aéreo.");
                            Console.ReadKey();
                            Console.WriteLine("\tAdemás, se encuentra Alexis Vega, listo para disparar");
                            Console.ReadKey();
                            Console.WriteLine("\nEl tiempo se agota, ¿qué debería hacer Santiago Giménez?");
                            Console.WriteLine("1. Dar pase a Johan Vázquez para que remate de cabeza");
                            Console.WriteLine("2. Filtrar pase para que Alexis Vega dispare a primer palo");
                            Console.Write("Seleccione una opción: ");
                            int jugadaFinal = Convert.ToInt32(Console.ReadLine());

                            if (jugadaFinal == 1)
                            {
                                Console.WriteLine("\tMala decisión: Johan Vázquez remata el balón con potencia; sin embargo, Dibu Martínez realiza una gran atajada,");
                                Console.ReadKey();
                                Console.WriteLine("\taprovechando su imponente estatura cercana a los dos metros.");
                                Console.ReadKey();
                                Console.WriteLine("\tEsta jugada representó la última oportunidad de México para ganar el partido");
                                Console.ReadKey();
                                Console.WriteLine("\tpor lo que Argentina se queda con este apretado encuentro:");
                                Console.ReadKey();
                                Console.WriteLine("\tel empate le favorece y le asegura su lugar en la siguiente fase.");
                                Console.WriteLine("\t---GAME OVER---");
                                Console.WriteLine("");
                                Console.ReadKey();
                            }
                            else if (jugadaFinal == 2)
                            {
                                Console.WriteLine("\tBuena decisión: Alexis Vega saca un disparo raso y fulminante al primer palo,");
                                Console.ReadKey();
                                Console.WriteLine("\timposible de alcanzar para Dibu Martínez, quien no logra llegar a tiempo para desviarlo.");
                                Console.ReadKey();
                                Console.WriteLine("\tLos jugadores mexicano y los aficionados festejan con euforia,");
                                Console.ReadKey();
                                Console.WriteLine("\tpor lo que hacen todo tipo de sacrificio para mantener el resultado");
                                Console.ReadKey();
                                Console.WriteLine("\ty evitar que Argentina empate");
                                Console.ReadKey();
                                Console.WriteLine("\tEl arbitro pital el final del partido...");
                                Console.ReadKey();
                                Console.WriteLine("\tLa selección azteca sale triunfadora de la serie,");
                                Console.ReadKey();
                                Console.WriteLine("\trompe la racha de tres partidos sin vencer a Argentina");
                                Console.ReadKey();
                                Console.WriteLine("\ty, además, consigue su ansiado pase al quinto partido.");
                                Console.ReadKey();
                                Console.WriteLine("\nGracias a tus acertadas decisiones, nuestra selección mexicana ha logrado su pase a la siguiente ronda.");
                                Console.ReadKey();
                                Console.WriteLine("¡FELICITACIONES!");
                                Console.ReadKey();

                                Console.Write("\n¿Deseas entrar al salón de la fama?: ");
                                char respuesta1 = Convert.ToChar(Console.ReadLine() ?? "");
                                // 1. IF-ELSE
                                if (respuesta1 == 's' || respuesta1 == 'S')
                                {
                                    Console.Write("¿Deseas que el mundo recuerde este momento con tu nombre?: ");
                                    char respuesta2 = Convert.ToChar(Console.ReadLine() ?? "");

                                    // 2. IF-ELSE
                                    if (respuesta2 == 's' || respuesta2 == 'S')
                                    {
                                        Console.Write("Ingresa tu nombre completo: ");
                                        string nombreJugador = Console.ReadLine() ?? "";

                                        // 3. IF-ELSE
                                        if (nombreJugador.Contains(" "))
                                        {
                                            Console.WriteLine("\tNombre registrado");
                                            Console.Write("Deseas que te presentemos tus datos?: ");
                                            char respuesta3 = Convert.ToChar(Console.ReadLine() ?? "");

                                            // 4. IF-ELSE
                                            if (respuesta3 == 's' || respuesta3 == 'S')
                                            {
                                                Console.WriteLine("\n---Datos del jugador---");
                                                Console.WriteLine("Usuario: " + username);
                                                Console.WriteLine("Nombre: " + nombreJugador);
                                                Console.WriteLine("Fecha del partido: " + DateTime.Now);
                                                Console.WriteLine("");
                                            }
                                            else
                                            {
                                                Console.WriteLine("\tUsted ha salido del videojuego...¡Vuelva a jugar pronto!");
                                                Console.WriteLine("");
                                                Console.ReadKey();
                                            }
                                        }
                                        else
                                        {
                                            Console.WriteLine("\tEl nombre debe contener al menos un espacio");
                                            Console.WriteLine("");
                                            Console.ReadKey();
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("\n\tUsted ha salido del videojuego...¡Vuelva a jugar pronto!");
                                        Console.WriteLine("");
                                        Console.ReadKey();
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("\n\tUsted ha salido del videojuego...¡Vuelva a jugar pronto!");
                                    Console.WriteLine("");
                                    Console.ReadKey();
                                }
                            }
                        }
                    }
                    else if (recuperacionDeBalon == 2)
                    {
                        Console.WriteLine("\tMala decisión: Edson comete una falta imprudente en el área chica y es expulsado por doble tarjeta amarilla,");
                        Console.ReadKey();
                        Console.WriteLine("\tEl arbitro checa el VAR y pita penalty.");
                        Console.ReadKey();
                        Console.WriteLine("\tLionel Messi acomoda el balón y ejecuta el tiro penal.");
                        Console.ReadKey();
                        Console.WriteLine("\tEsta anotación le da el triunfo a los argentinos;");
                        Console.ReadKey();
                        Console.WriteLine("\tla selección azteca no logró romper la mala racha de tres mundiales sin vencerlos");
                        Console.ReadKey();
                        Console.WriteLine("\ty quedó eliminada en la misma fase de siempre.");
                        Console.ReadKey();
                        Console.WriteLine("\t---GAME OVER---");
                        Console.WriteLine("");
                        Console.ReadKey();
                    }
                }
            }
            else if (salidaDelArquero == 2)
            {
                Console.WriteLine("\tMala decisión: Los defensores argentinos son bastante altos, por lo que en el juego aéreo recuperan el balón rapidamente.");
                Console.ReadKey();
                Console.WriteLine("\tRodrigo de Paul recupera el esférido en medio campo, cabecea el balón, le filtra un pase a profundidad al centro delantero Lautaro Martínez,");
                Console.ReadKey();
                Console.WriteLine("\tel cual le hace una finta y deja atrás al defensor mexicano Cesar Montes.");
                Console.ReadKey();
                Console.WriteLine("\tMemo ochoa intenta sale e intenta bloquear el disparo. Sin embargo, Lautaro realiza una vaselina para mandar el balón hacia las redes.");
                Console.ReadKey();
                Console.WriteLine("\tDe esta forma, la selección de Argentina sale victoriosa del Estadio Banorte con marcador de 1-0.");
                Console.ReadKey();
                Console.WriteLine("\t---GAME OVER---");
                Console.WriteLine("");
                Console.ReadKey();
            }
            break;

        case 2: // Se muestran las instrucciones
            Console.WriteLine("\nEl siguiente juego consiste en un partido de futbol correspondiente al Mundial de futbol del 2026 entre la selección de México vs Argentina.");
            Console.ReadKey();
            Console.WriteLine("El partido se encuentra en el tiempo agregado y el marcador actualmente es de 0-0, el cual le favorece al combinado albiceleste.");
            Console.ReadKey();
            Console.WriteLine("Tu objetivo es que la selección mexicana logre pasar al tan anhelado 5°to partido, correspondiente a los octavos de final.");
            Console.ReadKey();
            Console.WriteLine("Para lograrlo, debes elegir y tomar buenas desiciones, tecleando dígitos númericos, texto o caracteres, según sea el caso.");
            Console.WriteLine("");
            Console.ReadKey();
            break;

        case 3: // Termina con programa
            Console.WriteLine("\n\tUsted ha salido del videojuego...¡Vuelva a jugar pronto!");
            Console.WriteLine("");
            Console.ReadKey();
            break;
    }
}
catch (FormatException)
{
    Console.WriteLine("\tPor favor, ingrese solo números.");
    Console.WriteLine("");
    Console.ReadKey();
}



