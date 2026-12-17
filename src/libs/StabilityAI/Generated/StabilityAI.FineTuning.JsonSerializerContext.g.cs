
#nullable enable

namespace StabilityAI
{
    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Text.Json.JsonElement?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.Error))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelErrorCode), TypeInfoPropertyName = "SignatureModelErrorCode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelSummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Guid))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelSummaryStatus), TypeInfoPropertyName = "SignatureModelSummaryStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelSummaryProfileStatus), TypeInfoPropertyName = "SignatureModelSummaryProfileStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelSummaryProgress))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelPage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelFinding))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelFindingCode), TypeInfoPropertyName = "SignatureModelFindingCode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelProfile))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelProfileStatus2), TypeInfoPropertyName = "SignatureModelProfileStatus22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelProfileSummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelFinding>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelTrainingRun))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelSample))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelCheckpoint))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelSample>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModel))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelStatus), TypeInfoPropertyName = "SignatureModelStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelProfileStatus), TypeInfoPropertyName = "SignatureModelProfileStatus2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelProgress))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelCheckpoint>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelCreateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelCreateRequestBaseModel), TypeInfoPropertyName = "SignatureModelCreateRequestBaseModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelUpdateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelUpload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelUploadMethod), TypeInfoPropertyName = "SignatureModelUploadMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelUploadHeaders))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelUploads))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelUpload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelUploadsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelUploadsRequestFile>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelUploadsRequestFile))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(long))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelProfileRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelProfileRequestFile>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelProfileRequestFile))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelFinalizeRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.ListFineTunesProfileStatus), TypeInfoPropertyName = "ListFineTunesProfileStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelErrorCode?), TypeInfoPropertyName = "NullableSignatureModelErrorCode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Guid?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelSummaryStatus?), TypeInfoPropertyName = "NullableSignatureModelSummaryStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelSummaryProfileStatus?), TypeInfoPropertyName = "NullableSignatureModelSummaryProfileStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelFindingCode?), TypeInfoPropertyName = "NullableSignatureModelFindingCode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelProfileStatus2?), TypeInfoPropertyName = "NullableSignatureModelProfileStatus22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelStatus?), TypeInfoPropertyName = "NullableSignatureModelStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelProfileStatus?), TypeInfoPropertyName = "NullableSignatureModelProfileStatus2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelCreateRequestBaseModel?), TypeInfoPropertyName = "NullableSignatureModelCreateRequestBaseModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.SignatureModelUploadMethod?), TypeInfoPropertyName = "NullableSignatureModelUploadMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(long?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::StabilityAI.ListFineTunesProfileStatus?), TypeInfoPropertyName = "NullableListFineTunesProfileStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::StabilityAI.SignatureModelSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::StabilityAI.SignatureModelFinding>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::StabilityAI.SignatureModelSample>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::StabilityAI.SignatureModelCheckpoint>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::StabilityAI.SignatureModelUpload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::StabilityAI.SignatureModelUploadsRequestFile>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::StabilityAI.SignatureModelProfileRequestFile>))]
    internal sealed partial class FineTuningSourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
    /// <summary>
    ///
    /// </summary>
    public sealed partial class FineTuningSourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
        private static readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver Resolver = new LazyChunkResolver();

        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        internal static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver TypeInfoResolver => Resolver;


        private static readonly global::System.Text.Json.JsonSerializerOptions DefaultOptions = CreateDefaultOptions();

        /// <summary>
        ///
        /// </summary>
        public static FineTuningSourceGenerationContext Default { get; } = new(DefaultOptions);

        private FineTuningSourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options)
            : base(options)
        {
        }

        /// <inheritdoc />
        protected override global::System.Text.Json.JsonSerializerOptions? GeneratedSerializerOptions => DefaultOptions;

        /// <inheritdoc />
        public override global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(global::System.Type type)
        {
            return Resolver.GetTypeInfo(type, Options);
        }

        /// <summary>
        /// Adds this package's converters to <paramref name="options"/>.
        /// </summary>
        /// <remarks>
        /// A converter has to be on the options a chained resolver builds its JsonTypeInfo against,
        /// and a context resolves types from every package below it. Each package contributes only
        /// what it owns and calls down the chain for the rest, so the family's converter table is
        /// written once rather than copied into all of them.
        /// </remarks>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options)
        {
            options.Converters.Add(new global::StabilityAI.JsonConverters.AllOfJsonConverter<double?, object>());
            options.Converters.Add(new global::StabilityAI.JsonConverters.AllOfJsonConverter<double?, object>());
            options.Converters.Add(new global::StabilityAI.JsonConverters.AllOfJsonConverter<double?, object>());
            options.Converters.Add(new global::StabilityAI.JsonConverters.AllOfJsonConverter<string, object>());
            options.Converters.Add(new global::StabilityAI.JsonConverters.AllOfJsonConverter<string, object>());
            options.Converters.Add(new global::StabilityAI.JsonConverters.UnixTimestampJsonConverter());
            options.Converters.Add(new LazyEnumJsonConverterFactory());
        }

        private static global::System.Text.Json.JsonSerializerOptions CreateDefaultOptions()
        {
            var options = new global::System.Text.Json.JsonSerializerOptions
            {
                DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                TypeInfoResolver = Resolver,
            };
            AddConverters(options);

            return options;
        }


        private sealed class LazyEnumJsonConverterFactory : global::System.Text.Json.Serialization.JsonConverterFactory
        {
            public override bool CanConvert(global::System.Type typeToConvert)
            {
                return
                    typeToConvert == typeof(global::StabilityAI.SignatureModelErrorCode)

                    || typeToConvert == typeof(global::StabilityAI.SignatureModelErrorCode?)

                    || typeToConvert == typeof(global::StabilityAI.SignatureModelSummaryStatus)

                    || typeToConvert == typeof(global::StabilityAI.SignatureModelSummaryStatus?)

                    || typeToConvert == typeof(global::StabilityAI.SignatureModelSummaryProfileStatus)

                    || typeToConvert == typeof(global::StabilityAI.SignatureModelSummaryProfileStatus?)

                    || typeToConvert == typeof(global::StabilityAI.SignatureModelFindingCode)

                    || typeToConvert == typeof(global::StabilityAI.SignatureModelFindingCode?)

                    || typeToConvert == typeof(global::StabilityAI.SignatureModelProfileStatus2)

                    || typeToConvert == typeof(global::StabilityAI.SignatureModelProfileStatus2?)

                    || typeToConvert == typeof(global::StabilityAI.SignatureModelStatus)

                    || typeToConvert == typeof(global::StabilityAI.SignatureModelStatus?)

                    || typeToConvert == typeof(global::StabilityAI.SignatureModelProfileStatus)

                    || typeToConvert == typeof(global::StabilityAI.SignatureModelProfileStatus?)

                    || typeToConvert == typeof(global::StabilityAI.SignatureModelCreateRequestBaseModel)

                    || typeToConvert == typeof(global::StabilityAI.SignatureModelCreateRequestBaseModel?)

                    || typeToConvert == typeof(global::StabilityAI.SignatureModelUploadMethod)

                    || typeToConvert == typeof(global::StabilityAI.SignatureModelUploadMethod?)

                    || typeToConvert == typeof(global::StabilityAI.ListFineTunesProfileStatus)

                    || typeToConvert == typeof(global::StabilityAI.ListFineTunesProfileStatus?);
            }

            public override global::System.Text.Json.Serialization.JsonConverter CreateConverter(
                global::System.Type typeToConvert,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                if (typeToConvert == typeof(global::StabilityAI.SignatureModelErrorCode))
                {
                    return new global::StabilityAI.JsonConverters.SignatureModelErrorCodeJsonConverter();
                }

                if (typeToConvert == typeof(global::StabilityAI.SignatureModelErrorCode?))
                {
                    return new global::StabilityAI.JsonConverters.SignatureModelErrorCodeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::StabilityAI.SignatureModelSummaryStatus))
                {
                    return new global::StabilityAI.JsonConverters.SignatureModelSummaryStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::StabilityAI.SignatureModelSummaryStatus?))
                {
                    return new global::StabilityAI.JsonConverters.SignatureModelSummaryStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::StabilityAI.SignatureModelSummaryProfileStatus))
                {
                    return new global::StabilityAI.JsonConverters.SignatureModelSummaryProfileStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::StabilityAI.SignatureModelSummaryProfileStatus?))
                {
                    return new global::StabilityAI.JsonConverters.SignatureModelSummaryProfileStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::StabilityAI.SignatureModelFindingCode))
                {
                    return new global::StabilityAI.JsonConverters.SignatureModelFindingCodeJsonConverter();
                }

                if (typeToConvert == typeof(global::StabilityAI.SignatureModelFindingCode?))
                {
                    return new global::StabilityAI.JsonConverters.SignatureModelFindingCodeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::StabilityAI.SignatureModelProfileStatus2))
                {
                    return new global::StabilityAI.JsonConverters.SignatureModelProfileStatus2JsonConverter();
                }

                if (typeToConvert == typeof(global::StabilityAI.SignatureModelProfileStatus2?))
                {
                    return new global::StabilityAI.JsonConverters.SignatureModelProfileStatus2NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::StabilityAI.SignatureModelStatus))
                {
                    return new global::StabilityAI.JsonConverters.SignatureModelStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::StabilityAI.SignatureModelStatus?))
                {
                    return new global::StabilityAI.JsonConverters.SignatureModelStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::StabilityAI.SignatureModelProfileStatus))
                {
                    return new global::StabilityAI.JsonConverters.SignatureModelProfileStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::StabilityAI.SignatureModelProfileStatus?))
                {
                    return new global::StabilityAI.JsonConverters.SignatureModelProfileStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::StabilityAI.SignatureModelCreateRequestBaseModel))
                {
                    return new global::StabilityAI.JsonConverters.SignatureModelCreateRequestBaseModelJsonConverter();
                }

                if (typeToConvert == typeof(global::StabilityAI.SignatureModelCreateRequestBaseModel?))
                {
                    return new global::StabilityAI.JsonConverters.SignatureModelCreateRequestBaseModelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::StabilityAI.SignatureModelUploadMethod))
                {
                    return new global::StabilityAI.JsonConverters.SignatureModelUploadMethodJsonConverter();
                }

                if (typeToConvert == typeof(global::StabilityAI.SignatureModelUploadMethod?))
                {
                    return new global::StabilityAI.JsonConverters.SignatureModelUploadMethodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::StabilityAI.ListFineTunesProfileStatus))
                {
                    return new global::StabilityAI.JsonConverters.ListFineTunesProfileStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::StabilityAI.ListFineTunesProfileStatus?))
                {
                    return new global::StabilityAI.JsonConverters.ListFineTunesProfileStatusNullableJsonConverter();
                }
                throw new global::System.NotSupportedException($"No generated enum converter is registered for '{typeToConvert}'.");
            }
        }

        private sealed class LazyChunkResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            private readonly object _gate = new();
            private readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[] _resolvers = new global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[1];

            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                for (var index = 0; index < _resolvers.Length; index++)
                {
                    var typeInfo = GetResolver(index).GetTypeInfo(type, options);
                    if (typeInfo is not null)
                    {
                        return typeInfo;
                    }
                }

                return null;
            }

            private global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver GetResolver(int index)
            {
                var resolver = global::System.Threading.Volatile.Read(ref _resolvers[index]);
                if (resolver is not null)
                {
                    return resolver;
                }

                lock (_gate)
                {
                    return _resolvers[index] ??= CreateResolver(index);
                }
            }

            private static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver CreateResolver(int index)
            {
                return index switch
                {
                    0 => new FineTuningSourceGenerationContextChunk0(new global::System.Text.Json.JsonSerializerOptions()),
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}