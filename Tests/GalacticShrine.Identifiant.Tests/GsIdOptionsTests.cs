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

using System.Text.Json;
using GalacticShrine.Enumeration.GsId;
using GalacticShrine.GsId;
using GalacticShrine.Serialization.GsId;
using GalacticShrine.Tests.Shared;

namespace GalacticShrine.Tests.GsId;

public sealed class GsIdOptionsTests {

  private const string ValeurN = "0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF";
  private const string ValeurDMinuscule = "0123456789abcdef-01234567-89abcdef-01234567-89abcdef-0123456789abcdef";

  [Fact(DisplayName = "Options | Configurer | Modifie Les Formats Par Defaut")]
  public void Options_Configurer_ModifieLesFormatsParDefaut() {
    using var _ = new OptionsGsIdScope();

    Options.Configurer(
      Casse: CasseDIdentifiant.Minuscules,
      FormatTexte: FormatDIdentifiant.N,
      FormatJson: FormatDIdentifiant.N,
      FormatBaseDeDonnees: FormatDIdentifiant.D);

    Assert.Equal(CasseDIdentifiant.Minuscules, Options.CasseParDefaut);
    Assert.Equal(FormatDIdentifiant.N, Options.FormatTexteParDefaut);
    Assert.Equal(FormatDIdentifiant.N, Options.FormatJsonParDefaut);
    Assert.Equal(FormatDIdentifiant.D, Options.FormatBaseDeDonneesParDefaut);
  }

  [Fact(DisplayName = "Options | Reinitialiser | Restaure Les Valeurs Par Defaut")]
  public void Options_Reinitialiser_RestaureLesValeursParDefaut() {
    using var _ = new OptionsGsIdScope();
    Options.Configurer(
      Casse: CasseDIdentifiant.Minuscules,
      FormatTexte: FormatDIdentifiant.N,
      FormatJson: FormatDIdentifiant.N,
      FormatBaseDeDonnees: FormatDIdentifiant.D);

    Options.Reinitialiser();

    Assert.Equal(CasseDIdentifiant.Majuscules, Options.CasseParDefaut);
    Assert.Equal(FormatDIdentifiant.D, Options.FormatTexteParDefaut);
    Assert.Equal(FormatDIdentifiant.D, Options.FormatJsonParDefaut);
    Assert.Equal(FormatDIdentifiant.N, Options.FormatBaseDeDonneesParDefaut);
  }

  [Fact(DisplayName = "Options | Verrouiller | Empeche Les Modifications")]
  public void Options_Verrouiller_EmpecheLesModifications() {
    using var _ = new OptionsGsIdScope();

    Options.Verrouiller();

    Assert.True(Options.EstVerrouille);
    Assert.Throws<InvalidOperationException>(() => Options.CasseParDefaut = CasseDIdentifiant.Minuscules);
    Assert.Throws<InvalidOperationException>(() => Options.Configurer(FormatTexte: FormatDIdentifiant.N));
    Assert.Throws<InvalidOperationException>(() => Options.Reinitialiser());
  }

  [Fact(DisplayName = "GSID | To String | Respecte Les Options Texte Globales")]
  public void GSID_ToString_RespecteLesOptionsTexteGlobales() {
    using var _ = new OptionsGsIdScope();
    Options.Configurer(Casse: CasseDIdentifiant.Minuscules, FormatTexte: FormatDIdentifiant.D);
    var identifiant = GSID.Analyser(ValeurN);

    Assert.Equal(ValeurDMinuscule, identifiant.ToString());
  }

  [Fact(DisplayName = "GSID | Vers Chaine Normalisee | Respecte La Casse Globale")]
  public void GSID_VersChaineNormalisee_RespecteLaCasseGlobale() {
    using var _ = new OptionsGsIdScope();
    Options.CasseParDefaut = CasseDIdentifiant.Minuscules;
    var identifiant = GSID.Analyser(ValeurN);

    Assert.Equal(ValeurN.ToLowerInvariant(), identifiant.VersChaineNormalisee());
  }

  [Fact(DisplayName = "GSID | Equals Et Get Hash Code | Sont Coherents")]
  public void GSID_EqualsEtGetHashCode_SontCoherents() {
    var identifiantA = GSID.Analyser(ValeurN);
    var identifiantB = GSID.Analyser(ValeurN.ToLowerInvariant());
    var autre = GSID.Nouveau();

    Assert.True(identifiantA.Equals(identifiantB));
    Assert.Equal(identifiantA.GetHashCode(), identifiantB.GetHashCode());
    Assert.False(identifiantA.Equals(autre));
  }

  [Theory(DisplayName = "Parseur | Analyser | Avec Longueur Invalide Leve Exception")]
  [InlineData("X")]
  [InlineData("0123456789ABCDEF")]
  [InlineData("0123456789ABCDEF-01234567-89ABCDEF")]
  public void Parseur_Analyser_AvecLongueurInvalide_LeveException(string valeur) {
    Assert.ThrowsAny<Exception>(() => GSID.Analyser(valeur));
  }

  [Fact(DisplayName = "Convertisseur Json | Sans Format Explicite | Respecte Les Options Json Globales")]
  public void ConvertisseurJson_SansFormatExplicite_RespecteLesOptionsJsonGlobales() {
    using var _ = new OptionsGsIdScope();
    Options.Configurer(Casse: CasseDIdentifiant.Minuscules, FormatJson: FormatDIdentifiant.N);
    var optionsJson = new JsonSerializerOptions();
    optionsJson.Converters.Add(new ConvertisseurJson());
    var identifiant = GSID.Analyser(ValeurN);

    string json = JsonSerializer.Serialize(identifiant, optionsJson);

    Assert.Equal($"\"{ValeurN.ToLowerInvariant()}\"", json);
  }
}
