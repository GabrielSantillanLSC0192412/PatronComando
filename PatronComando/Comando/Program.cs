using System;

namespace RefactoringGuru.DesignPatterns.Command.Conceptual
{
    // La interfaz Command declara un método para ejecutar un comando.
    public interface ICommand
    {
        void Execute();
    }

    // Algunas comandos pueden implementar operaciones simples de forma directa.
    class SimpleCommand : ICommand
    {
        private string _payload = string.Empty;

        public SimpleCommand(string payload)
        {
            this._payload = payload;
        }

        public void Execute()
        {
            Console.WriteLine($"SimpleCommand: Mira, puedo hacer cosas sencillas como imprimir ({this._payload})");
        }
    }

    // Sin embargo, algunos comandos pueden delegar más trabajo a otros objetos llamados receptores.
    class ComplexCommand : ICommand
    {
        private Receiver _receiver;

        // Datos de contexto, necesarios para iniciar el receptor.
        private string _a;

        private string _b;

        // Los comandos pueden aceptar uno o varios receptores junto con cualquier dato de contexto a través del constructor.
        public ComplexCommand(Receiver receiver, string a, string b)
        {
            this._receiver = receiver;
            this._a = a;
            this._b = b;
        }

        // Los comandos pueden delegar operaciones a otros objetos.
        public void Execute()
        {
            Console.WriteLine("ComplexCommand: Las tareas complejas deben ser realizadas por un objeto receptor");
            this._receiver.DoSomething(this._a);
            this._receiver.DoSomethingElse(this._b);
        }
    }

    // La clase Receptor contiene algunas lógicas de negocio importantes. 
    // Ellas saben cómo llevar a cabo las operaciones asociadas a las solicitudes.
    //De hecho, cualquier clase puede actuar como un receptor.
    class Receiver
    {
        public void DoSomething(string a)
        {
            Console.WriteLine($"Receptor: Trabajando en ({a}.)");
        }

        public void DoSomethingElse(string b)
        {
            Console.WriteLine($"Receptor: También trabajo en ({b}.)");
        }
    }

    // El Invocador esta asociado a uno o varios comandos.
    // Envía una solicitud al comando.
    class Invoker
    {
        private ICommand _onStart;

        private ICommand _onFinish;

        // Inicializa los comandos.
        public void SetOnStart(ICommand command)
        {
            this._onStart = command;
        }

        public void SetOnFinish(ICommand command)
        {
            this._onFinish = command;
        }

        // El Invocador no depende de clases concretas de comandos.
        // El Invocador pasa la solicitud al comando de manera indirecta, ejecutando un comando.
        public void DoSomethingImportant()
        {
            Console.WriteLine("Invocador: ¿Alguien quiere que se haga algo antes de que comience?");
            if (this._onStart is ICommand)
            {
                this._onStart.Execute();
            }
            
            Console.WriteLine("Invocador: ...haciendo algo realmente importante...");
            
            Console.WriteLine("Invocador: ¿Alguien quiere que se haga algo después de que termine?");
            if (this._onFinish is ICommand)
            {
                this._onFinish.Execute();
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // El código del cliente puede parametrizar un invocador con cualquier comando.
            Invoker invoker = new Invoker();
            invoker.SetOnStart(new SimpleCommand("Di hola"));
            Receiver receiver = new Receiver();
            invoker.SetOnFinish(new ComplexCommand(receiver, "Enviar gmail", "Salvar reporte"));

            invoker.DoSomethingImportant();
        }
    }
}
