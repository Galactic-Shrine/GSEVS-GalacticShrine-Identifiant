/**
 * Copyright © 2017-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2017-2026, Galactic-Shrine - Tous droits réservés.
 * 
 * Mozilla Public License 2.0 / Licence Publique Mozilla 2.0
 *
 * This Source Code Form is subject to the terms of the Mozilla Public License, v. 2.0.
 * If a copy of the MPL was not distributed with this file, You can obtain one at https://mozilla.org/MPL/2.0/.
 * Modifications to this file must be shared under the same Mozilla Public License, v. 2.0.
 *
 * Cette Forme de Code Source est soumise aux termes de la Licence Publique Mozilla, version 2.0.
 * Si une copie de la MPL ne vous a pas été distribuée avec ce fichier, vous pouvez en obtenir une à l'adresse suivante : https://mozilla.org/MPL/2.0/.
 * Les modifications apportées à ce fichier doivent être partagées sous la même Licence Publique Mozilla, v. 2.0.
 **/

using System;
using System.Text.Json;
using GalacticShrine.Enumeration.GsId;
using GalacticShrine.Exceptions.GsId;
using GalacticShrine.GsId;
using GalacticShrine.Serialization.GsId;

namespace GalacticShrine.Tests.GsId;

public sealed class GsIdTests {

  private const string ValeurN = "0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF";
  private const string ValeurD = "0123456789ABCDEF-01234567-89ABCDEF-01234567-89ABCDEF-0123456789ABCDEF";

  [Fact(DisplayName = "GsId | Constantes | Doivent Correspondre Au Format Officiel")]
  public void Constantes_DoiventCorrespondreAuFormatOfficiel() {
    Assert.Equal(32, Constantes.LongueurDOctets);
    Assert.Equal(64, Constantes.LongueurHexadecimale);
    Assert.Equal(69, Constantes.LongueurFormatee);
    Assert.Equal("16-8-8-8-8-16", Constantes.MotifDeGroupesD);
  }

  [Fact(DisplayName = "GsId | Nouveau | Retourne Un Identifiant Non Vide")]
  public void Nouveau_RetourneUnIdentifiantNonVide() {
    var identifiant = GSID.Nouveau();
    Assert.False(identifiant.EstVide);
    Assert.Equal(Constantes.LongueurDOctets, identifiant.VersTableauDOctets().Length);
  }

  [Fact(DisplayName = "GsId | Nouveau | Retourne Des Identifiants Differents")]
  public void Nouveau_RetourneDesIdentifiantsDifferents() {
    Assert.NotEqual(GSID.Nouveau(), GSID.Nouveau());
  }

  [Fact(DisplayName = "GsId | Vide | Retourne Une Valeur Composee De Zeros")]
  public void Vide_RetourneUneValeurComposeeDeZeros() {
    Assert.True(GSID.Vide.EstVide);
    Assert.Equal(new string('0', Constantes.LongueurHexadecimale), GSID.Vide.VersChaine(FormatDIdentifiant.N, CasseDIdentifiant.Majuscules));
  }

  [Fact(DisplayName = "Analyser | Avec Formats Net D | Retourne Le Meme Identifiant")]
  public void Analyser_AvecFormatsNetD_RetourneLeMemeIdentifiant() {
    var depuisN = GSID.Analyser(ValeurN);
    var depuisD = GSID.Analyser(ValeurD);
    Assert.Equal(depuisN, depuisD);
    Assert.True(depuisN == depuisD);
    Assert.False(depuisN != depuisD);
  }

  [Theory(DisplayName = "Essayer D Analyser | Avec Valeur Invalide | Retourne False")]
  [InlineData(null)]
  [InlineData("")]
  [InlineData("   ")]
  [InlineData("ABC")]
  public void EssayerDAnalyser_AvecValeurInvalide_RetourneFalse(string? Valeur) {
    Assert.False(GSID.EssayerDAnalyser(Valeur, out var resultat));
    Assert.True(resultat.EstVide);
  }

  [Fact(DisplayName = "Analyser | Avec Caractere Non Hexadecimal | Leve GsId Format Exception")]
  public void Analyser_AvecCaractereNonHexadecimal_LeveGsIdFormatException() {
    Assert.Throws<GsIdFormatException>(() => GSID.Analyser(new string('Z', Constantes.LongueurHexadecimale)));
  }

  [Theory(DisplayName = "GsId | Vers Chaine | Respecte Le Format Et La Casse")]
  [InlineData(FormatDIdentifiant.N, CasseDIdentifiant.Majuscules, ValeurN)]
  [InlineData(FormatDIdentifiant.N, CasseDIdentifiant.Minuscules, "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef")]
  [InlineData(FormatDIdentifiant.D, CasseDIdentifiant.Majuscules, ValeurD)]
  [InlineData(FormatDIdentifiant.D, CasseDIdentifiant.Minuscules, "0123456789abcdef-01234567-89abcdef-01234567-89abcdef-0123456789abcdef")]
  public void VersChaine_RespecteLeFormatEtLaCasse(FormatDIdentifiant Format, CasseDIdentifiant Casse, string ValeurAttendue) {
    var identifiant = GSID.Analyser(ValeurN);
    Assert.Equal(ValeurAttendue, identifiant.VersChaine(Format, Casse));
  }

  [Fact(DisplayName = "Normaliser | Avec Format D | Retourne Format N Selon La Casse Demandee")]
  public void Normaliser_AvecFormatD_RetourneFormatNSelonLaCasseDemandee() {
    Assert.Equal(ValeurN, Parseur.Normaliser(ValeurD, CasseDIdentifiant.Majuscules));
    Assert.Equal(ValeurN.ToLowerInvariant(), Parseur.Normaliser(ValeurD, CasseDIdentifiant.Minuscules));
  }

  [Fact(DisplayName = "GsId | Validateur | Verifie Le Format Demande")]
  public void Validateur_VerifieLeFormatDemande() {
    Assert.True(Validateur.EstValide(ValeurN));
    Assert.True(Validateur.EstValide(ValeurD, FormatDIdentifiant.D));
    Assert.False(Validateur.EstValide(ValeurD, FormatDIdentifiant.N));
  }

  [Fact(DisplayName = "Essayer Formater | Avec Tampon Trop Petit | Retourne False")]
  public void EssayerFormater_AvecTamponTropPetit_RetourneFalse() {
    var identifiant = GSID.Analyser(ValeurN);
    Span<char> tampon = stackalloc char[4];
    Assert.False(identifiant.EssayerFormater(tampon, out var caracteresEcrits, FormatDIdentifiant.N, CasseDIdentifiant.Majuscules));
    Assert.Equal(0, caracteresEcrits);
  }

  [Fact(DisplayName = "Essayer Formater | Avec Tampon Suffisant | Ecrit La Valeur")]
  public void EssayerFormater_AvecTamponSuffisant_EcritLaValeur() {
    var identifiant = GSID.Analyser(ValeurN);
    Span<char> tampon = stackalloc char[Constantes.LongueurHexadecimale];
    Assert.True(identifiant.EssayerFormater(tampon, out var caracteresEcrits, FormatDIdentifiant.N, CasseDIdentifiant.Majuscules));
    Assert.Equal(Constantes.LongueurHexadecimale, caracteresEcrits);
    Assert.Equal(ValeurN, new string(tampon));
  }

  [Fact(DisplayName = "GsId | Convertisseur Json | Serialise Et Deserialise Un GsId")]
  public void ConvertisseurJson_SerialiseEtDeserialiseUnGsId() {
    var options = new JsonSerializerOptions();
    options.Converters.Add(new ConvertisseurJson(FormatDIdentifiant.N));
    var identifiant = GSID.Analyser(ValeurN);
    var json = JsonSerializer.Serialize(identifiant, options);
    var resultat = JsonSerializer.Deserialize<GSID>(json, options);
    Assert.Equal(identifiant, resultat);
  }
}
