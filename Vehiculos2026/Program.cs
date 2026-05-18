Carro carro1 = new Carro();
carro1.Marca = "Toyota";
carro1.Modelo = "Corolla";
carro1.Año = 2020;
carro1.NumeroPuertas = 4;
carro1.TipoCombustible = "Gasolina";

Carro carro2 = new Carro();
carro2.Marca = "Tesla";
carro2.Modelo = "Model 3";
carro2.Año = 2023;
carro2.NumeroPuertas = 4;
carro2.TipoCombustible = "Electrico";

Moto moto1 = new Moto();
moto1.Marca = "Honda";
moto1.Modelo = "CBR";
moto1.Año = 2021;
moto1.Cilindrada = 250;
moto1.TieneMaletero = false;

Moto moto2 = new Moto();
moto2.Marca = "Yamaha";
moto2.Modelo = "NMAX";
moto2.Año = 2022;
moto2.Cilindrada = 155;
moto2.TieneMaletero = true;

Console.WriteLine("INFORMACION DE LOS VEHICULOS");
Console.WriteLine("---------------------------------------------");

carro1.MostrarInformacion();
carro2.MostrarInformacion();
moto1.MostrarInformacion();
moto2.MostrarInformacion();

Console.WriteLine("---------------------------------------------");
Console.WriteLine("Ya puede cerrar el programa");