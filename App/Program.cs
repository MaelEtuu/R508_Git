using App.Context;
using App.DTO;
using App.Mappers;
using App.Models;
using App.Models.Directory;
using App.Models.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(); 
builder.Services.AddScoped<IDataRepository<Produit>, ProduitManager>();
builder.Services.AddScoped<IDataRepository<Marque>, MarqueManager>();
builder.Services.AddScoped<IDataRepository<TypeProduit>, TypeProduitManager>();

// Mappers
builder.Services.AddAutoMapper(typeof(MapperProfile));

//Cycles
builder.Services.AddControllers()
    .AddJsonOptions(opt =>
    {
        opt.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        opt.JsonSerializerOptions.WriteIndented = true;
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

//https://github.com/Reachip/R508

/*
-- TABLE Marque
CREATE TABLE public."marque"
(
   "idMarque" SERIAL PRIMARY KEY,
   "nomMarque" VARCHAR(100) NOT NULL
);

-- TABLE TypeProduit
CREATE TABLE public."typeProduit"
(
   "idTypeProduit" SERIAL PRIMARY KEY,
   "nomTypeProduit" VARCHAR(100) NOT NULL
);

-- TABLE Produit
CREATE TABLE public."produit"
(
   "idProduit" SERIAL PRIMARY KEY,
   "nomProduit" VARCHAR(150) NOT NULL,
   "description" TEXT,
   "nomPhoto" VARCHAR(255),
   "uriPhoto" VARCHAR(255),
   "idTypeProduit" INT NOT NULL,
   "idMarque" INT NOT NULL,
   "stockReel" INT DEFAULT 0,
   "stockMin" INT DEFAULT 0,
   "stockMax" INT DEFAULT 0,
   CONSTRAINT fk_produit_marque FOREIGN KEY ("idMarque") 
       REFERENCES public."marque" ("idMarque") ON DELETE CASCADE,
   CONSTRAINT fk_produit_typeProduit FOREIGN KEY ("idTypeProduit") 
       REFERENCES public."typeProduit" ("idTypeProduit") ON DELETE CASCADE
);
   
-- Reset des séquences
   ALTER SEQUENCE public."marque_idMarque_seq" RESTART WITH 1;
   ALTER SEQUENCE public."typeProduit_idTypeProduit_seq" RESTART WITH 1;
   ALTER SEQUENCE public."produit_idProduit_seq" RESTART WITH 1; 
   
   TRUNCATE TABLE public."produit" RESTART IDENTITY CASCADE;
   TRUNCATE TABLE public."marque" RESTART IDENTITY CASCADE;
   TRUNCATE TABLE public."typeProduit" RESTART IDENTITY CASCADE;
   
   -- Marques
   INSERT INTO public."marque" ("nomMarque") VALUES
     ('Koenigsegg'),      -- 1
     ('Ferrari'),         -- 2
     ('Rolex'),           -- 3
     ('Bugatti'),         -- 4
     ('Patek Philippe'),  -- 5
     ('Lamborghini'),     -- 6
     ('Seiko'),           -- 7
     ('Citizen'),         -- 8
     ('Maserati');        -- 9  <-- ajouté pour SUV et berlines
   
   -- Types
   INSERT INTO public."typeProduit" ("nomTypeProduit") VALUES
     ('Hypercar'),  -- 1
     ('Supercar'),  -- 2
     ('Montre'),    -- 3
     ('SUV'),       -- 4
     ('Berline'),   -- 5
     ('Sac'),       -- 6
     ('Bracelet'),  -- 7
     ('Collier');   -- 8
   
   -- Produits
   INSERT INTO public."produit" 
      ("nomProduit", "description", "nomPhoto", "uriPhoto", "idTypeProduit", "idMarque", "stockReel", "stockMin", "stockMax")
   VALUES
      -- Hypercars
      ('Jesko', 'Koenigsegg Jesko : Hypercar suédoise avec un V8 biturbo 5.0L de 1600ch, capable de dépasser les 480 km/h.', 'jesko.jpeg', 'images/jesko.jpeg', 1, 1, 2, 1, 10),
      ('Koenigsegg Regera', 'Hybride unique avec système Direct Drive. V8 biturbo 1500ch combiné à 3 moteurs électriques, offrant une accélération fulgurante sans boîte de vitesses traditionnelle.', 'regera.jpeg', 'images/regera.jpg', 1, 1, 1, 0, 5),
      ('Koenigsegg Agera RS', 'Ancien détenteur du record de vitesse mondial. V8 biturbo 1341ch, carrosserie légère en fibre de carbone.', 'agera_rs.jpeg', 'images/agera_rs.webp', 1, 1, 2, 1, 8),
      ('Chiron Super Sport', 'Bugatti Chiron Super Sport : Moteur W16 quad-turbo de 8.0L, 1600ch, vitesse maximale annoncée de 490 km/h.', 'chiron.jpeg', 'images/chironss.jpeg', 1, 4, 1, 0, 5),
      ('LaFerrari', 'Ferrari LaFerrari : Hybride V12 6.3L atmosphérique + moteur électrique, puissance totale de 963ch.', 'laferrari.jpeg', 'images/laferrari.jpg', 1, 2, 3, 1, 6),
      ('Aventador SVJ', 'Lamborghini Aventador SVJ : V12 atmosphérique 6.5L de 770ch, record du Nürburgring en 2018.', 'aventador.jpeg', 'images/aventadorsvj.jpg', 1, 6, 2, 1, 5),
   
      -- Supercars
      ('Huracan', 'Lamborghini Huracan : V10 atmosphérique 5.2L de 610ch, une supercar équilibrée entre puissance et confort.', 'huracan.jpeg', 'images/huracan.webp', 2, 6, 5, 1, 8),
      ('488 GTB', 'Ferrari 488 GTB : V8 biturbo de 670ch, un équilibre entre performance et agilité.', '488.jpeg', 'images/488.jpg', 2, 2, 4, 1, 7),
   
      -- SUV
      ('Urus', 'Lamborghini Urus : SUV de luxe avec V8 4.0L biturbo de 650ch, capable de 305 km/h.', 'urus.jpeg', 'images/urus.jpg', 4, 6, 3, 1, 6),
      ('Levante Trofeo', 'Maserati Levante Trofeo : SUV haut de gamme avec V8 Ferrari 3.8L de 580ch.', 'levante.jpeg', 'images/levante.jpg', 4, 9, 2, 1, 5), -- Maserati = 9
      ('Koenigsegg Gemera', 'Le premier Mega-GT 4 places de Koenigsegg. Moteur 3 cylindres 2.0L Freevalve + hybridation électrique, 1700ch au total.', 'gemera.jpeg', 'images/gemera.jpg', 4, 1, 3, 1, 6),
   
      -- Berlines
      ('Quattroporte', 'Maserati Quattroporte : Berline de luxe avec moteur V6 et V8 Ferrari.', 'quattroporte.jpeg', 'images/quattroporte.webp', 5, 9, 2, 1, 6), -- Maserati = 9
   
      -- Montres
      ('Rolex Submariner', 'Rolex Submariner : Montre de plongée iconique, résistante à 300m, lunette céramique.', 'submariner.jpeg', 'images/submariner.jpg', 3, 3, 10, 2, 20),
      ('Patek Philippe Nautilus', 'Patek Philippe Nautilus : Montre de luxe rare, acier et or, icône de l’horlogerie suisse.', 'nautilus.jpeg', 'images/nautilus.webp', 3, 5, 1, 0, 3),
      ('Seiko Prospex Diver', 'Seiko Prospex Diver : Montre japonaise robuste pour la plongée, rapport qualité/prix exceptionnel.', 'seiko.jpeg', 'images/seiko.webp', 3, 7, 8, 2, 15),
      ('Citizen Eco-Drive', 'Citizen Eco-Drive : Montre à énergie solaire, précision japonaise et fiabilité.', 'citizen.jpeg', 'images/citizen.webp', 3, 8, 12, 3, 20),
   
      -- Colliers
      ('Collier Koenigsegg Edition Carbone', 'Collier en fibre de carbone et titane, inspiré du design des hypercars Koenigsegg. Édition limitée pour passionnés de performance et de luxe.', 'collier_koenigsegg.jpeg', 'images/collier_koenigsegg.jpg', 8, 1, 1, 0, 3),
   
      -- Bracelets
      ('Bracelet Koenigsegg Carbone', 'Bracelet en fibre de carbone inspiré des hypercars Koenigsegg, édition limitée.', 'bracelet_koenigsegg.jpeg', 'images/bracelet_koenigsegg.jpg', 7, 1, 5, 1, 10);
*/