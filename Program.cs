//string[] meses =
//{
  //  "janeiro",
   // "fevereiro",
   // "março",
   // "abril"
//};

//int contador = 0;

//while(contador <= meses.Length)
//{
   // Console.WriteLine(meses[contador]);
  //  contador++;
//};

String[] usuarios = new string[50];

bool sair = false;
int contador = 0;

while (!sair)
{
    Console.WriteLine("1 - Cadastrar usuário");
    Console.WriteLine("2 - Listar usuários");
    Console.WriteLine("3 - Sair");
    int opacaoSelecionada = int.Parse(Console.ReadLine()!);

    switch (opacaoSelecionada)
    {
        case 1 :
            Console.WriteLine("Digite o nome do usuário");
            string nomeUsuario = Console.ReadLine()!;

            usuarios[contador] = nomeUsuario;
            contador++;
            break;

        case 2 :
            Console.WriteLine("Segue abaixo sua lista de usuários");
            int contadorInterno = 0;
            
            while(contadorInterno < usuarios.Length)
            {
                if(usuarios[contadorInterno]!= null)
                {
                   Console.WriteLine(usuarios[contadorInterno]); 
                }
                
                contadorInterno = contadorInterno + 1;
            } 
            break;

        default :
            sair = true;
            break;
    }
}
