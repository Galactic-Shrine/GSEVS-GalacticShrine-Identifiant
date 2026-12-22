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
using GalacticShrine.Exceptions.GsId;
using GalacticShrine.GsId;
using GalacticShrine.Serialization.GsId;
using GalacticShrine.Tests.Shared;

namespace GalacticShrine.Tests.GsId;

public sealed class GsIdConfigurationTests {

  private const string ValeurN = "0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF";

  [Fact(DisplayName = "GSID | Vers Chaine | Avec Format Invalide Leve GsId Format Exception")]
  public void GSID_VersChaine_AvecFormatInvalide_LeveGsIdFormatException() {
    GSID identifiant = GSID.Analyser(ValeurN);

    Assert.Throws<GsIdFormatException>(() => identifiant.VersChaine((FormatDIdentifiant)999, CasseDIdentifiant.Majuscules));
  }

  [Fact(DisplayName = "GSID | Essayer Formater | Avec Format Invalide Leve GsId Format Exception")]
  public void GSID_EssayerFormater_AvecFormatInvalide_LeveGsIdFormatException() {
    GSID identifiant = GSID.Analyser(ValeurN);

    Assert.Throws<GsIdFormatException>(() => {
      char[] destination = new char[Constantes.LongueurFormatee];
      identifiant.EssayerFormater(destination.AsSpan(), out _, (FormatDIdentifiant)999, CasseDIdentifiant.Majuscules);
    });
  }

  [Fact(DisplayName = "GSID | Essayer Formater | Avec Texte De Format Invalide Leve GsId Format Exception")]
  public void GSID_EssayerFormater_AvecTexteDeFormatInvalide_LeveGsIdFormatException() {
    GSID identifiant = GSID.Analyser(ValeurN);

    Assert.Throws<GsIdFormatException>(() => {
      char[] destination = new char[Constantes.LongueurFormatee];
      identifiant.EssayerFormater(destination.AsSpan(), out _, "X".AsSpan());
    });
  }

  [Fact(DisplayName = "GSID | To String | Avec Format Invalide Leve GsId Format Exception")]
  public void GSID_ToString_AvecFormatInvalide_LeveGsIdFormatException() {
    GSID identifiant = GSID.Analyser(ValeurN);

    Assert.Throws<GsIdFormatException>(() => identifiant.ToString("X", null));
  }

  [Fact(DisplayName = "GSID | Vers Tableau DOctets | Retourne32 Octets")]
  public void GSID_VersTableauDOctets_Retourne32Octets() {
    GSID identifiant = GSID.Analyser(ValeurN);

    byte[] octets = identifiant.VersTableauDOctets();

    Assert.Equal(Constantes.LongueurDOctets, octets.Length);
    Assert.Contains(octets, octet => octet != 0);
  }

  [Fact(DisplayName = "GSID | Vide | Vers Tableau DOctets Retourne32 Octets Zero")]
  public void GSID_Vide_VersTableauDOctets_Retourne32OctetsZero() {
    byte[] octets = GSID.Vide.VersTableauDOctets();

    Assert.Equal(Constantes.LongueurDOctets, octets.Length);
    Assert.All(octets, octet => Assert.Equal(0, octet));
  }

  [Fact(DisplayName = "Options | Format Texte Par Defaut | Avec Valeur Invalide Leve Argument Out Of Range Exception")]
  public void Options_FormatTexteParDefaut_AvecValeurInvalide_LeveArgumentOutOfRangeException() {
    using var _ = new OptionsGsIdScope();

    Assert.Throws<ArgumentOutOfRangeException>(() => Options.FormatTexteParDefaut = (FormatDIdentifiant)999);
  }

  [Fact(DisplayName = "Options | Format Json Par Defaut | Avec Valeur Invalide Leve Argument Out Of Range Exception")]
  public void Options_FormatJsonParDefaut_AvecValeurInvalide_LeveArgumentOutOfRangeException() {
    using var _ = new OptionsGsIdScope();

    Assert.Throws<ArgumentOutOfRangeException>(() => Options.FormatJsonParDefaut = (FormatDIdentifiant)999);
  }

  [Fact(DisplayName = "Options | Format Base De Donnees Par Defaut | Avec Valeur Invalide Leve Argument Out Of Range Exception")]
  public void Options_FormatBaseDeDonneesParDefaut_AvecValeurInvalide_LeveArgumentOutOfRangeException() {
    using var _ = new OptionsGsIdScope();

    Assert.Throws<ArgumentOutOfRangeException>(() => Options.FormatBaseDeDonneesParDefaut = (FormatDIdentifiant)999);
  }

  [Fact(DisplayName = "Convertisseur Json | Read | Avec Token Non String Leve Json Exception")]
  public void ConvertisseurJson_Read_AvecTokenNonString_LeveJsonException() {
    var optionsJson = new JsonSerializerOptions();
    optionsJson.Converters.Add(new ConvertisseurJson());

    Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<GSID>("123", optionsJson));
  }
}
