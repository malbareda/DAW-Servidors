using System.Reflection;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace WebApplication1;

// ============================================================
// LAZY LOADING + RETORNAR ENTITATS PER L'API (copieu-la tal qual)
// ============================================================
// Amb UseLazyLoadingProxies(), EF no us dona un Curs: us dona un CursProxy,
// una subclasse que crea ell mateix i que sobreescriu les navegacions virtual
// per carregar-les quan s'hi accedeix.
//
// Quan l'API retorna UNA entitat (no una llista), el serialitzador fa servir
// el tipus real (CursProxy) i:
//   - no veu els [JsonIgnore], perquè el proxy sobreescriu les propietats sense ells
//     → surten totes les navegacions i hi pot haver cicles;
//   - hi afegeix una propietat "lazyLoader" que és interna d'EF.
//
// Aquesta funció arregla els proxies: deixa només les propietats de l'entitat
// original que no porten [JsonIgnore]. Es registra una sola vegada al Program.cs.
public static class JsonProxies
{
    public static void Arreglar(JsonTypeInfo info)
    {
        if (info.Kind != JsonTypeInfoKind.Object) return;
        if (info.Type.Namespace != "Castle.Proxies") return;   // només els proxies d'EF

        Type original = info.Type.BaseType!;                    // CursProxy → Curs

        for (int i = info.Properties.Count - 1; i >= 0; i--)
        {
            var nom = (info.Properties[i].AttributeProvider as MemberInfo)?.Name;
            var propietat = nom is null ? null : original.GetProperty(nom);

            if (propietat is null || propietat.IsDefined(typeof(JsonIgnoreAttribute)))
                info.Properties.RemoveAt(i);
        }
    }
}
