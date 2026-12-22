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
using System.Reflection;
using GalacticShrine.Enumeration.GsId;
using GalacticShrine.GsId;

namespace GalacticShrine.Tests.Shared;

/**
 * <summary>
 *   [FR] Réinitialise les options globales GsId avant et après un test.
 *   [EN] Resets global GsId options before and after a test.
 * </summary>
 **/
public sealed class OptionsGsIdScope : IDisposable {

	private const BindingFlags Drapeaux = BindingFlags.Static | BindingFlags.NonPublic;

	public OptionsGsIdScope() => ReinitialiserFortement();

	public void Dispose() => ReinitialiserFortement();

	public static void ReinitialiserFortement() {

		var TypeOptions = typeof(Options);

		TypeOptions.GetField("_EstVerrouille", Drapeaux)?.SetValue(null, false);
		TypeOptions.GetField("_CasseParDefaut", Drapeaux)?.SetValue(null, CasseDIdentifiant.Majuscules);
		TypeOptions.GetField("_FormatTexteParDefaut", Drapeaux)?.SetValue(null, FormatDIdentifiant.D);
		TypeOptions.GetField("_FormatJsonParDefaut", Drapeaux)?.SetValue(null, FormatDIdentifiant.D);
		TypeOptions.GetField("_FormatBaseDeDonneesParDefaut", Drapeaux)?.SetValue(null, FormatDIdentifiant.N);
	}
}
