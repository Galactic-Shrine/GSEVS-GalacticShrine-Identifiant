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

public sealed class GsIdContratsLimitesTests {

  private const string ValeurN = "0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF";
  private const string ValeurD = "0123456789ABCDEF-01234567-89ABCDEF-01234567-89ABCDEF-0123456789ABCDEF";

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

  [Fact(DisplayName = "Parseur | Normaliser | Avec Tirets Mal Places Leve GsId Format Exception")]
  public void Parseur_Normaliser_AvecTiretsMalPlaces_LeveGsIdFormatException() {
    char[] caracteres = ValeurD.ToCharArray();
    caracteres[0] = '-';
    caracteres[16] = '0';
    string valeurInvalide = new string(caracteres);

    Assert.Throws<GsIdFormatException>(() => Parseur.Normaliser(valeurInvalide));
  }

  [Fact(DisplayName = "Parseur | Normaliser | Avec Espaces Autour Rogne La Valeur")]
  public void Parseur_Normaliser_AvecEspacesAutour_RogneLaValeur() {
    string resultat = Parseur.Normaliser("  \t" + ValeurN.ToLowerInvariant() + "  \r\n", CasseDIdentifiant.Majuscules);

    Assert.Equal(ValeurN, resultat);
  }

  [Fact(DisplayName = "Validateur | Est Valide | Avec Format N Seulement Retourne True Pour N Seulement")]
  public void Validateur_EstValide_AvecFormatNSeulement_RetourneTruePourNSeulement() {
    Assert.True(Validateur.EstValide(ValeurN, FormatDIdentifiant.N));
    Assert.False(Validateur.EstValide(ValeurD, FormatDIdentifiant.N));
  }

  [Fact(DisplayName = "Validateur | Est Valide | Avec Format D Seulement Retourne True Pour D Seulement")]
  public void Validateur_EstValide_AvecFormatDSeulement_RetourneTruePourDSeulement() {
    Assert.True(Validateur.EstValide(ValeurD, FormatDIdentifiant.D));
    Assert.False(Validateur.EstValide(ValeurN, FormatDIdentifiant.D));
  }

  [Fact(DisplayName = "Convertisseur Json | Constructeur Format Seulement | Utilise La Casse Globale")]
  public void ConvertisseurJson_ConstructeurFormatSeulement_UtiliseLaCasseGlobale() {
    using var _ = new OptionsGsIdScope();
    Options.CasseParDefaut = CasseDIdentifiant.Minuscules;
    var optionsJson = new JsonSerializerOptions();
    optionsJson.Converters.Add(new ConvertisseurJson(FormatDIdentifiant.N));
    GSID identifiant = GSID.Analyser(ValeurN);

    string json = JsonSerializer.Serialize(identifiant, optionsJson);

    Assert.Equal($"\"{ValeurN.ToLowerInvariant()}\"", json);
  }
}
