using System;

namespace RevitExportDataBatch.Models
{
    public class ElementData : IEquatable<ElementData>
    {
        public string Category { get; set; } = string.Empty;
        public string Family { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string RvtLinkFileName { get; set; } = string.Empty;
        public string GEN_FAM_EspecialidadNumero { get; set; } = string.Empty;
        public string GEN_FAM_EspecialidadCodigo { get; set; } = string.Empty;
        public string GEN_FAM_Clasificacion { get; set; } = string.Empty;
        public string TypeMark { get; set; } = string.Empty;
        public string GEN_FAM_DescripcionFamilia { get; set; } = string.Empty;
        public string GEN_FAM_DescripcionTipo { get; set; } = string.Empty;

        public bool Equals(ElementData? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return Category == other.Category &&
                   Family == other.Family &&
                   Type == other.Type &&
                   RvtLinkFileName == other.RvtLinkFileName &&
                   GEN_FAM_EspecialidadNumero == other.GEN_FAM_EspecialidadNumero &&
                   GEN_FAM_EspecialidadCodigo == other.GEN_FAM_EspecialidadCodigo &&
                   GEN_FAM_Clasificacion == other.GEN_FAM_Clasificacion &&
                   TypeMark == other.TypeMark &&
                   GEN_FAM_DescripcionFamilia == other.GEN_FAM_DescripcionFamilia &&
                   GEN_FAM_DescripcionTipo == other.GEN_FAM_DescripcionTipo;
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as ElementData);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                var hash = 17;
                hash = hash * 23 + (Category?.GetHashCode() ?? 0);
                hash = hash * 23 + (Family?.GetHashCode() ?? 0);
                hash = hash * 23 + (Type?.GetHashCode() ?? 0);
                hash = hash * 23 + (RvtLinkFileName?.GetHashCode() ?? 0);
                hash = hash * 23 + (GEN_FAM_EspecialidadNumero?.GetHashCode() ?? 0);
                hash = hash * 23 + (GEN_FAM_EspecialidadCodigo?.GetHashCode() ?? 0);
                hash = hash * 23 + (GEN_FAM_Clasificacion?.GetHashCode() ?? 0);
                hash = hash * 23 + (TypeMark?.GetHashCode() ?? 0);
                hash = hash * 23 + (GEN_FAM_DescripcionFamilia?.GetHashCode() ?? 0);
                hash = hash * 23 + (GEN_FAM_DescripcionTipo?.GetHashCode() ?? 0);
                return hash;
            }
        }
    }
}
