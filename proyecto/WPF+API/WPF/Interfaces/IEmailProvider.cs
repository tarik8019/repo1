namespace WPF.Interfaces
{
    public interface IEmailProvider
    {

        public Task EnviarCorreoAsync(string destinatario, string asunto, string cuerpo);

    }
}
