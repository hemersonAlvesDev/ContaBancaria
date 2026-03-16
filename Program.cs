namespace atvContaBancaria
{  
    public delegate void NotificacaoAlerta(string mensagem);

    public class ContaBancaria
    {
        
        private string _titular;
        private double _saldo;
        private double _limiteExtra;

        
        public string Titular
        {
            get { return _titular; }
            set { _titular = value; }
        }

        public double Saldo
        {
            get { return _saldo; }
            private set { _saldo = value; } 
        }

        public double LimiteExtra
        {
            get { return _limiteExtra; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Erro: O limite extra não pode ser negativo. Definindo como 0.");
                    _limiteExtra = 0;
                }
                else
                {
                    _limiteExtra = value;
                }
            }
        }

        
        public ContaBancaria(string titular, double saldoInicial, double limiteExtra)
        {
            Titular = titular;
            Saldo = saldoInicial;
            LimiteExtra = limiteExtra; 
        }

        
        public void Depositar(double valor)
        {
            if (valor > 0)
            {
                Saldo += valor;
                Console.WriteLine($"Depósito de R$ {valor:F2} realizado com sucesso.");
            }
        }

        public void Sacar(double valor, NotificacaoAlerta alerta)
        {
            if (valor <= (Saldo + LimiteExtra))
            {
                Saldo -= valor;
                Console.WriteLine($"Saque de R$ {valor:F2} realizado. Saldo atual: R$ {Saldo:F2}");

                
                if (valor > 1000.00 || Saldo < 0)
                {
                    string msg = $"ALERTA: Saque de alto valor ou uso de limite detectado na conta de {Titular}.";
                    alerta(msg); 
                }
            }
            else
            {
                Console.WriteLine("Saldo insuficiente para realizar o saque.");
            }
        }
    }

    
    class Program
    {
        
        static void EnviarEmail(string msg)
        {
            Console.WriteLine($"[E-mail] >> {msg}");
        }

        static void EnviarSMS(string msg)
        {
            Console.WriteLine($"[SMS]    >> {msg}");
        }

        static void Main(string[] args)
        {

            
            ContaBancaria minhaConta = new ContaBancaria("Hemerson Alves", 500.00, 200.00);


        }
    }
}
