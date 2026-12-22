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

namespace GalacticShrine.Tests.GsId;

public sealed class GsIdJsonTests {

  private const string ValeurN = "0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF";
  private const string ValeurDMinuscule = "0123456789abcdef-01234567-89abcdef-01234567-89abcdef-0123456789abcdef";

  [Fact(DisplayName = "Generateur D Identifiants | Nouveau | Retourne Un Identifiant Non Vide")]
  public void GenerateurDIdentifiants_Nouveau_RetourneUnIdentifiantNonVide() {
    GSID identifiant = GenerateurDIdentifiants.Nouveau();

    Assert.False(identifiant.EstVide);
    Assert.Equal(Constantes.LongueurDOctets, identifiant.VersTableauDOctets().Length);
  }

  [Fact(DisplayName = "GSID | Operateurs Egalite Et Difference | Sont Coherents")]
  public void GSID_OperateursEgaliteEtDifference_SontCoherents() {
    GSID gauche = GSID.Analyser(ValeurN);
    GSID droite = GSID.Analyser(ValeurN.ToLowerInvariant());
    GSID autre = GSID.Vide;

    Assert.True(gauche == droite);
    Assert.False(gauche != droite);
    Assert.Equal(gauche, droite);
    Assert.True(gauche != autre);
  }

  [Fact(DisplayName = "Convertisseur Json | Write | Avec Format Et Casse Explicites Ecrit La Valeur Attendue")]
  public void ConvertisseurJson_Write_AvecFormatEtCasseExplicites_EcritLaValeurAttendue() {
    var options = new JsonSerializerOptions();
    options.Converters.Add(new ConvertisseurJson(FormatDIdentifiant.D, CasseDIdentifiant.Minuscules));
    GSID identifiant = GSID.Analyser(ValeurN);

    string json = JsonSerializer.Serialize(identifiant, options);

    Assert.Equal($"\"{ValeurDMinuscule}\"", json);
  }

  [Fact(DisplayName = "Convertisseur Json | Read | Avec Valeur Vide Leve Json Exception")]
  public void ConvertisseurJson_Read_AvecValeurVide_LeveJsonException() {
    var options = new JsonSerializerOptions();
    options.Converters.Add(new ConvertisseurJson());

    Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<GSID>("\"\"", options));
  }

  [Fact(DisplayName = "Convertisseur Json | Read | Avec Valeur Invalide Leve Json Exception")]
  public void ConvertisseurJson_Read_AvecValeurInvalide_LeveJsonException() {
    var options = new JsonSerializerOptions();
    options.Converters.Add(new ConvertisseurJson());

    Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<GSID>("\"ABC\"", options));
  }
}
