namespace zadaniemaui8._2;

public partial class MainPage : ContentPage
{
	public string Nazwa { get; set; }
	public double Cena { get; set; }
	public string Opis { get; set; }

	public MainPage()
	{
		InitializeComponent();

		Nazwa = "Laptop ASUS";
		Cena = 4299.99;
		Opis = "Szybki laptop z procesorem i5, 16GB RAM, dysk SSD 512GB";

		this.BindingContext = this;
	}
}