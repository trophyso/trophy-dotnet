using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace TrophyApi;

[JsonConverter(typeof(AdminCurrencySerializer))]
public enum AdminCurrency
{
    [EnumMember(Value = "USD")]
    Usd,

    [EnumMember(Value = "CAD")]
    Cad,

    [EnumMember(Value = "EUR")]
    Eur,

    [EnumMember(Value = "GBP")]
    Gbp,

    [EnumMember(Value = "AED")]
    Aed,

    [EnumMember(Value = "AFN")]
    Afn,

    [EnumMember(Value = "ALL")]
    All,

    [EnumMember(Value = "AMD")]
    Amd,

    [EnumMember(Value = "ARS")]
    Ars,

    [EnumMember(Value = "AUD")]
    Aud,

    [EnumMember(Value = "AZN")]
    Azn,

    [EnumMember(Value = "BAM")]
    Bam,

    [EnumMember(Value = "BDT")]
    Bdt,

    [EnumMember(Value = "BGN")]
    Bgn,

    [EnumMember(Value = "BHD")]
    Bhd,

    [EnumMember(Value = "BIF")]
    Bif,

    [EnumMember(Value = "BND")]
    Bnd,

    [EnumMember(Value = "BOB")]
    Bob,

    [EnumMember(Value = "BRL")]
    Brl,

    [EnumMember(Value = "BWP")]
    Bwp,

    [EnumMember(Value = "BYN")]
    Byn,

    [EnumMember(Value = "BZD")]
    Bzd,

    [EnumMember(Value = "CDF")]
    Cdf,

    [EnumMember(Value = "CHF")]
    Chf,

    [EnumMember(Value = "CLP")]
    Clp,

    [EnumMember(Value = "CNY")]
    Cny,

    [EnumMember(Value = "COP")]
    Cop,

    [EnumMember(Value = "CRC")]
    Crc,

    [EnumMember(Value = "CVE")]
    Cve,

    [EnumMember(Value = "CZK")]
    Czk,

    [EnumMember(Value = "DJF")]
    Djf,

    [EnumMember(Value = "DKK")]
    Dkk,

    [EnumMember(Value = "DOP")]
    Dop,

    [EnumMember(Value = "DZD")]
    Dzd,

    [EnumMember(Value = "EGP")]
    Egp,

    [EnumMember(Value = "ERN")]
    Ern,

    [EnumMember(Value = "ETB")]
    Etb,

    [EnumMember(Value = "GEL")]
    Gel,

    [EnumMember(Value = "GHS")]
    Ghs,

    [EnumMember(Value = "GNF")]
    Gnf,

    [EnumMember(Value = "GTQ")]
    Gtq,

    [EnumMember(Value = "HKD")]
    Hkd,

    [EnumMember(Value = "HNL")]
    Hnl,

    [EnumMember(Value = "HRK")]
    Hrk,

    [EnumMember(Value = "HUF")]
    Huf,

    [EnumMember(Value = "IDR")]
    Idr,

    [EnumMember(Value = "ILS")]
    Ils,

    [EnumMember(Value = "INR")]
    Inr,

    [EnumMember(Value = "IQD")]
    Iqd,

    [EnumMember(Value = "IRR")]
    Irr,

    [EnumMember(Value = "ISK")]
    Isk,

    [EnumMember(Value = "JMD")]
    Jmd,

    [EnumMember(Value = "JOD")]
    Jod,

    [EnumMember(Value = "JPY")]
    Jpy,

    [EnumMember(Value = "KES")]
    Kes,

    [EnumMember(Value = "KHR")]
    Khr,

    [EnumMember(Value = "KMF")]
    Kmf,

    [EnumMember(Value = "KRW")]
    Krw,

    [EnumMember(Value = "KWD")]
    Kwd,

    [EnumMember(Value = "KZT")]
    Kzt,

    [EnumMember(Value = "LBP")]
    Lbp,

    [EnumMember(Value = "LKR")]
    Lkr,

    [EnumMember(Value = "LYD")]
    Lyd,

    [EnumMember(Value = "MAD")]
    Mad,

    [EnumMember(Value = "MDL")]
    Mdl,

    [EnumMember(Value = "MGA")]
    Mga,

    [EnumMember(Value = "MKD")]
    Mkd,

    [EnumMember(Value = "MMK")]
    Mmk,

    [EnumMember(Value = "MOP")]
    Mop,

    [EnumMember(Value = "MUR")]
    Mur,

    [EnumMember(Value = "MXN")]
    Mxn,

    [EnumMember(Value = "MYR")]
    Myr,

    [EnumMember(Value = "MZN")]
    Mzn,

    [EnumMember(Value = "NAD")]
    Nad,

    [EnumMember(Value = "NGN")]
    Ngn,

    [EnumMember(Value = "NIO")]
    Nio,

    [EnumMember(Value = "NOK")]
    Nok,

    [EnumMember(Value = "NPR")]
    Npr,

    [EnumMember(Value = "NZD")]
    Nzd,

    [EnumMember(Value = "OMR")]
    Omr,

    [EnumMember(Value = "PAB")]
    Pab,

    [EnumMember(Value = "PEN")]
    Pen,

    [EnumMember(Value = "PHP")]
    Php,

    [EnumMember(Value = "PKR")]
    Pkr,

    [EnumMember(Value = "PLN")]
    Pln,

    [EnumMember(Value = "PYG")]
    Pyg,

    [EnumMember(Value = "QAR")]
    Qar,

    [EnumMember(Value = "RON")]
    Ron,

    [EnumMember(Value = "RSD")]
    Rsd,

    [EnumMember(Value = "RUB")]
    Rub,

    [EnumMember(Value = "RWF")]
    Rwf,

    [EnumMember(Value = "SAR")]
    Sar,

    [EnumMember(Value = "SDG")]
    Sdg,

    [EnumMember(Value = "SEK")]
    Sek,

    [EnumMember(Value = "SGD")]
    Sgd,

    [EnumMember(Value = "SOS")]
    Sos,

    [EnumMember(Value = "SYP")]
    Syp,

    [EnumMember(Value = "THB")]
    Thb,

    [EnumMember(Value = "TND")]
    Tnd,

    [EnumMember(Value = "TOP")]
    Top,

    [EnumMember(Value = "TRY")]
    Try,

    [EnumMember(Value = "TTD")]
    Ttd,

    [EnumMember(Value = "TWD")]
    Twd,

    [EnumMember(Value = "TZS")]
    Tzs,

    [EnumMember(Value = "UAH")]
    Uah,

    [EnumMember(Value = "UGX")]
    Ugx,

    [EnumMember(Value = "UYU")]
    Uyu,

    [EnumMember(Value = "UZS")]
    Uzs,

    [EnumMember(Value = "VND")]
    Vnd,

    [EnumMember(Value = "XAF")]
    Xaf,

    [EnumMember(Value = "XOF")]
    Xof,

    [EnumMember(Value = "YER")]
    Yer,

    [EnumMember(Value = "ZAR")]
    Zar,

    [EnumMember(Value = "ZWL")]
    Zwl,
}

internal class AdminCurrencySerializer
    : global::System.Text.Json.Serialization.JsonConverter<AdminCurrency>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        AdminCurrency
    > _stringToEnum = new()
    {
        { "USD", AdminCurrency.Usd },
        { "CAD", AdminCurrency.Cad },
        { "EUR", AdminCurrency.Eur },
        { "GBP", AdminCurrency.Gbp },
        { "AED", AdminCurrency.Aed },
        { "AFN", AdminCurrency.Afn },
        { "ALL", AdminCurrency.All },
        { "AMD", AdminCurrency.Amd },
        { "ARS", AdminCurrency.Ars },
        { "AUD", AdminCurrency.Aud },
        { "AZN", AdminCurrency.Azn },
        { "BAM", AdminCurrency.Bam },
        { "BDT", AdminCurrency.Bdt },
        { "BGN", AdminCurrency.Bgn },
        { "BHD", AdminCurrency.Bhd },
        { "BIF", AdminCurrency.Bif },
        { "BND", AdminCurrency.Bnd },
        { "BOB", AdminCurrency.Bob },
        { "BRL", AdminCurrency.Brl },
        { "BWP", AdminCurrency.Bwp },
        { "BYN", AdminCurrency.Byn },
        { "BZD", AdminCurrency.Bzd },
        { "CDF", AdminCurrency.Cdf },
        { "CHF", AdminCurrency.Chf },
        { "CLP", AdminCurrency.Clp },
        { "CNY", AdminCurrency.Cny },
        { "COP", AdminCurrency.Cop },
        { "CRC", AdminCurrency.Crc },
        { "CVE", AdminCurrency.Cve },
        { "CZK", AdminCurrency.Czk },
        { "DJF", AdminCurrency.Djf },
        { "DKK", AdminCurrency.Dkk },
        { "DOP", AdminCurrency.Dop },
        { "DZD", AdminCurrency.Dzd },
        { "EGP", AdminCurrency.Egp },
        { "ERN", AdminCurrency.Ern },
        { "ETB", AdminCurrency.Etb },
        { "GEL", AdminCurrency.Gel },
        { "GHS", AdminCurrency.Ghs },
        { "GNF", AdminCurrency.Gnf },
        { "GTQ", AdminCurrency.Gtq },
        { "HKD", AdminCurrency.Hkd },
        { "HNL", AdminCurrency.Hnl },
        { "HRK", AdminCurrency.Hrk },
        { "HUF", AdminCurrency.Huf },
        { "IDR", AdminCurrency.Idr },
        { "ILS", AdminCurrency.Ils },
        { "INR", AdminCurrency.Inr },
        { "IQD", AdminCurrency.Iqd },
        { "IRR", AdminCurrency.Irr },
        { "ISK", AdminCurrency.Isk },
        { "JMD", AdminCurrency.Jmd },
        { "JOD", AdminCurrency.Jod },
        { "JPY", AdminCurrency.Jpy },
        { "KES", AdminCurrency.Kes },
        { "KHR", AdminCurrency.Khr },
        { "KMF", AdminCurrency.Kmf },
        { "KRW", AdminCurrency.Krw },
        { "KWD", AdminCurrency.Kwd },
        { "KZT", AdminCurrency.Kzt },
        { "LBP", AdminCurrency.Lbp },
        { "LKR", AdminCurrency.Lkr },
        { "LYD", AdminCurrency.Lyd },
        { "MAD", AdminCurrency.Mad },
        { "MDL", AdminCurrency.Mdl },
        { "MGA", AdminCurrency.Mga },
        { "MKD", AdminCurrency.Mkd },
        { "MMK", AdminCurrency.Mmk },
        { "MOP", AdminCurrency.Mop },
        { "MUR", AdminCurrency.Mur },
        { "MXN", AdminCurrency.Mxn },
        { "MYR", AdminCurrency.Myr },
        { "MZN", AdminCurrency.Mzn },
        { "NAD", AdminCurrency.Nad },
        { "NGN", AdminCurrency.Ngn },
        { "NIO", AdminCurrency.Nio },
        { "NOK", AdminCurrency.Nok },
        { "NPR", AdminCurrency.Npr },
        { "NZD", AdminCurrency.Nzd },
        { "OMR", AdminCurrency.Omr },
        { "PAB", AdminCurrency.Pab },
        { "PEN", AdminCurrency.Pen },
        { "PHP", AdminCurrency.Php },
        { "PKR", AdminCurrency.Pkr },
        { "PLN", AdminCurrency.Pln },
        { "PYG", AdminCurrency.Pyg },
        { "QAR", AdminCurrency.Qar },
        { "RON", AdminCurrency.Ron },
        { "RSD", AdminCurrency.Rsd },
        { "RUB", AdminCurrency.Rub },
        { "RWF", AdminCurrency.Rwf },
        { "SAR", AdminCurrency.Sar },
        { "SDG", AdminCurrency.Sdg },
        { "SEK", AdminCurrency.Sek },
        { "SGD", AdminCurrency.Sgd },
        { "SOS", AdminCurrency.Sos },
        { "SYP", AdminCurrency.Syp },
        { "THB", AdminCurrency.Thb },
        { "TND", AdminCurrency.Tnd },
        { "TOP", AdminCurrency.Top },
        { "TRY", AdminCurrency.Try },
        { "TTD", AdminCurrency.Ttd },
        { "TWD", AdminCurrency.Twd },
        { "TZS", AdminCurrency.Tzs },
        { "UAH", AdminCurrency.Uah },
        { "UGX", AdminCurrency.Ugx },
        { "UYU", AdminCurrency.Uyu },
        { "UZS", AdminCurrency.Uzs },
        { "VND", AdminCurrency.Vnd },
        { "XAF", AdminCurrency.Xaf },
        { "XOF", AdminCurrency.Xof },
        { "YER", AdminCurrency.Yer },
        { "ZAR", AdminCurrency.Zar },
        { "ZWL", AdminCurrency.Zwl },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        AdminCurrency,
        string
    > _enumToString = new()
    {
        { AdminCurrency.Usd, "USD" },
        { AdminCurrency.Cad, "CAD" },
        { AdminCurrency.Eur, "EUR" },
        { AdminCurrency.Gbp, "GBP" },
        { AdminCurrency.Aed, "AED" },
        { AdminCurrency.Afn, "AFN" },
        { AdminCurrency.All, "ALL" },
        { AdminCurrency.Amd, "AMD" },
        { AdminCurrency.Ars, "ARS" },
        { AdminCurrency.Aud, "AUD" },
        { AdminCurrency.Azn, "AZN" },
        { AdminCurrency.Bam, "BAM" },
        { AdminCurrency.Bdt, "BDT" },
        { AdminCurrency.Bgn, "BGN" },
        { AdminCurrency.Bhd, "BHD" },
        { AdminCurrency.Bif, "BIF" },
        { AdminCurrency.Bnd, "BND" },
        { AdminCurrency.Bob, "BOB" },
        { AdminCurrency.Brl, "BRL" },
        { AdminCurrency.Bwp, "BWP" },
        { AdminCurrency.Byn, "BYN" },
        { AdminCurrency.Bzd, "BZD" },
        { AdminCurrency.Cdf, "CDF" },
        { AdminCurrency.Chf, "CHF" },
        { AdminCurrency.Clp, "CLP" },
        { AdminCurrency.Cny, "CNY" },
        { AdminCurrency.Cop, "COP" },
        { AdminCurrency.Crc, "CRC" },
        { AdminCurrency.Cve, "CVE" },
        { AdminCurrency.Czk, "CZK" },
        { AdminCurrency.Djf, "DJF" },
        { AdminCurrency.Dkk, "DKK" },
        { AdminCurrency.Dop, "DOP" },
        { AdminCurrency.Dzd, "DZD" },
        { AdminCurrency.Egp, "EGP" },
        { AdminCurrency.Ern, "ERN" },
        { AdminCurrency.Etb, "ETB" },
        { AdminCurrency.Gel, "GEL" },
        { AdminCurrency.Ghs, "GHS" },
        { AdminCurrency.Gnf, "GNF" },
        { AdminCurrency.Gtq, "GTQ" },
        { AdminCurrency.Hkd, "HKD" },
        { AdminCurrency.Hnl, "HNL" },
        { AdminCurrency.Hrk, "HRK" },
        { AdminCurrency.Huf, "HUF" },
        { AdminCurrency.Idr, "IDR" },
        { AdminCurrency.Ils, "ILS" },
        { AdminCurrency.Inr, "INR" },
        { AdminCurrency.Iqd, "IQD" },
        { AdminCurrency.Irr, "IRR" },
        { AdminCurrency.Isk, "ISK" },
        { AdminCurrency.Jmd, "JMD" },
        { AdminCurrency.Jod, "JOD" },
        { AdminCurrency.Jpy, "JPY" },
        { AdminCurrency.Kes, "KES" },
        { AdminCurrency.Khr, "KHR" },
        { AdminCurrency.Kmf, "KMF" },
        { AdminCurrency.Krw, "KRW" },
        { AdminCurrency.Kwd, "KWD" },
        { AdminCurrency.Kzt, "KZT" },
        { AdminCurrency.Lbp, "LBP" },
        { AdminCurrency.Lkr, "LKR" },
        { AdminCurrency.Lyd, "LYD" },
        { AdminCurrency.Mad, "MAD" },
        { AdminCurrency.Mdl, "MDL" },
        { AdminCurrency.Mga, "MGA" },
        { AdminCurrency.Mkd, "MKD" },
        { AdminCurrency.Mmk, "MMK" },
        { AdminCurrency.Mop, "MOP" },
        { AdminCurrency.Mur, "MUR" },
        { AdminCurrency.Mxn, "MXN" },
        { AdminCurrency.Myr, "MYR" },
        { AdminCurrency.Mzn, "MZN" },
        { AdminCurrency.Nad, "NAD" },
        { AdminCurrency.Ngn, "NGN" },
        { AdminCurrency.Nio, "NIO" },
        { AdminCurrency.Nok, "NOK" },
        { AdminCurrency.Npr, "NPR" },
        { AdminCurrency.Nzd, "NZD" },
        { AdminCurrency.Omr, "OMR" },
        { AdminCurrency.Pab, "PAB" },
        { AdminCurrency.Pen, "PEN" },
        { AdminCurrency.Php, "PHP" },
        { AdminCurrency.Pkr, "PKR" },
        { AdminCurrency.Pln, "PLN" },
        { AdminCurrency.Pyg, "PYG" },
        { AdminCurrency.Qar, "QAR" },
        { AdminCurrency.Ron, "RON" },
        { AdminCurrency.Rsd, "RSD" },
        { AdminCurrency.Rub, "RUB" },
        { AdminCurrency.Rwf, "RWF" },
        { AdminCurrency.Sar, "SAR" },
        { AdminCurrency.Sdg, "SDG" },
        { AdminCurrency.Sek, "SEK" },
        { AdminCurrency.Sgd, "SGD" },
        { AdminCurrency.Sos, "SOS" },
        { AdminCurrency.Syp, "SYP" },
        { AdminCurrency.Thb, "THB" },
        { AdminCurrency.Tnd, "TND" },
        { AdminCurrency.Top, "TOP" },
        { AdminCurrency.Try, "TRY" },
        { AdminCurrency.Ttd, "TTD" },
        { AdminCurrency.Twd, "TWD" },
        { AdminCurrency.Tzs, "TZS" },
        { AdminCurrency.Uah, "UAH" },
        { AdminCurrency.Ugx, "UGX" },
        { AdminCurrency.Uyu, "UYU" },
        { AdminCurrency.Uzs, "UZS" },
        { AdminCurrency.Vnd, "VND" },
        { AdminCurrency.Xaf, "XAF" },
        { AdminCurrency.Xof, "XOF" },
        { AdminCurrency.Yer, "YER" },
        { AdminCurrency.Zar, "ZAR" },
        { AdminCurrency.Zwl, "ZWL" },
    };

    public override AdminCurrency Read(
        ref global::System.Text.Json.Utf8JsonReader reader,
        global::System.Type typeToConvert,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        var stringValue =
            reader.GetString()
            ?? throw new global::System.Exception("The JSON value could not be read as a string.");
        return _stringToEnum.TryGetValue(stringValue, out var enumValue) ? enumValue : default;
    }

    public override void Write(
        global::System.Text.Json.Utf8JsonWriter writer,
        AdminCurrency value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override AdminCurrency ReadAsPropertyName(
        ref global::System.Text.Json.Utf8JsonReader reader,
        global::System.Type typeToConvert,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        var stringValue =
            reader.GetString()
            ?? throw new global::System.Exception(
                "The JSON property name could not be read as a string."
            );
        return _stringToEnum.TryGetValue(stringValue, out var enumValue) ? enumValue : default;
    }

    public override void WriteAsPropertyName(
        global::System.Text.Json.Utf8JsonWriter writer,
        AdminCurrency value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
