
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace StabilityAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.Engine? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.EngineType? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.Error? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<string>? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.ClipGuidancePreset? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.Sampler? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.TextPrompt? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public float? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::StabilityAI.TextPrompt>? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public byte[]? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.InitImageMode? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.GenerationRequestOptionalParams? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.UpscaleImageRequestBody? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.ImageToImageRequestBody? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.ImageToImageRequestBodyDiscriminator? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.ImageToImageRequestBodyDiscriminatorInitImageMode? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.ImageToImageUsingImageStrengthRequestBody? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.ImageToImageUsingImageStrengthRequestBodyVariant1? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.ImageToImageUsingStepScheduleRequestBody? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.ImageToImageUsingStepScheduleRequestBodyVariant1? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.MaskingRequestBody? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.MaskingRequestBodyDiscriminator? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.MaskingRequestBodyDiscriminatorMaskSource? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.MaskingUsingMaskImageRequestBody? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.MaskingUsingMaskImageRequestBodyVariant1? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.MaskingUsingInitImageAlphaRequestBody? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.MaskingUsingInitImageAlphaRequestBodyVariant1? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.TextToImageRequestBody? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.TextToImageRequestBodyVariant1? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.AccountResponseBody? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::StabilityAI.OrganizationMembership>? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.OrganizationMembership? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.BalanceResponseBody? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::StabilityAI.Engine>? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.FinishReason? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.Image? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.ImageFinishReason? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.ContentModerationResponse? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.ContentModerationResponseName? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.ImageJSONResponse? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.AllOf<double?, object>? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.ImageJSONResponseFinishReason? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.AudioJSONResponse? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.AudioJSONResponseFinishReason? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.AsyncGenerationResponse? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.StylePreset? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.InpaintingSearchModeRequestBody? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.InpaintingSearchModeRequestBodyMode? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.InpaintingSearchModeRequestBodyOutputFormat? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.InpaintingMaskingModeRequestBody? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.InpaintingMaskingModeRequestBodyMode? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.InpaintingMaskingModeRequestBodyOutputFormat? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.AspectRatio? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelError? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelErrorCode? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelSummary? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Guid? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelSummaryStatus? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelSummaryProfileStatus? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelSummaryProgress? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.DateTime? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelPage? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelSummary>? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelFinding? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelFindingCode? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelProfile? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelProfileStatus2? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelProfileSummary? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelFinding>? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelTrainingRun? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelSample? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelCheckpoint? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelSample>? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModel? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelStatus? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelProfileStatus? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelProgress? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelCheckpoint>? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelCreateRequest? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelCreateRequestBaseModel? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelUpdateRequest? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelUpload? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelUploadMethod? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelUploadHeaders? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelUploads? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelUpload>? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelUploadsRequest? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelUploadsRequestFile>? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelUploadsRequestFile? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public long? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelProfileRequest? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::StabilityAI.SignatureModelProfileRequestFile>? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelProfileRequestFile? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.SignatureModelFinalizeRequest? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateV2alphaGenerationStableImageUpscaleRequest? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateV2alphaGenerationStableImageUpscaleRequestOutputFormat? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateV2alphaGenerationStableImageInpaintRequest? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateV2alphaGenerationStableImageInpaintRequestDiscriminator? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateV2alphaGenerationStableImageInpaintRequestDiscriminatorMode? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.Create3dStableFast3dRequest? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.Create3dStableFast3dRequestTextureResolution? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.Create3dStableFast3dRequestRemesh? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.Create3dStablePointAware3dRequest? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.Create3dStablePointAware3dRequestTextureResolution? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.Create3dStablePointAware3dRequestRemesh? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.Create3dStablePointAware3dRequestTargetType? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateAudioStableAudio2TextToAudioRequest? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateAudioStableAudio2TextToAudioRequestModel? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateAudioStableAudio2TextToAudioRequestOutputFormat? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateAudioStableAudio2AudioToAudioRequest? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateAudioStableAudio2AudioToAudioRequestModel? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateAudioStableAudio2AudioToAudioRequestOutputFormat? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateAudioStableAudio2InpaintRequest? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateAudioStableAudio2InpaintRequestOutputFormat? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateAudioStableAudioTextToAudioRequest? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateAudioStableAudioTextToAudioRequestModel? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateAudioStableAudioTextToAudioRequestOutputFormat? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateAudioStableAudioAudioToAudioRequest? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateAudioStableAudioAudioToAudioRequestModel? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateAudioStableAudioAudioToAudioRequestOutputFormat? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateAudioStableAudioInpaintRequest? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateAudioStableAudioInpaintRequestModel? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateAudioStableAudioInpaintRequestOutputFormat? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageUpscaleConservativeRequest? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageUpscaleConservativeRequestOutputFormat? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageUpscaleCreativeRequest? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageUpscaleCreativeRequestOutputFormat? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageUpscaleFastRequest? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageUpscaleFastRequestOutputFormat? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageEditEraseRequest? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageEditEraseRequestOutputFormat? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageEditInpaintRequest? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageEditInpaintRequestOutputFormat? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageEditOutpaintRequest? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageEditOutpaintRequestOutputFormat? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageEditSearchAndReplaceRequest? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageEditSearchAndReplaceRequestOutputFormat? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageEditSearchAndRecolorRequest? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageEditSearchAndRecolorRequestOutputFormat? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageEditRemoveBackgroundRequest? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageEditRemoveBackgroundRequestOutputFormat? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageEditReplaceBackgroundAndRelightRequest? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageEditReplaceBackgroundAndRelightRequestKeepOriginalBackground? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageEditReplaceBackgroundAndRelightRequestLightSourceDirection? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageEditReplaceBackgroundAndRelightRequestOutputFormat? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageGenerateUltraRequest? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageGenerateUltraRequestOutputFormat? Type152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageGenerateCoreRequest? Type153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageGenerateCoreRequestOutputFormat? Type154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageGenerateSd3Request? Type155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.AllOf<string, object>? Type156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageGenerateSd3RequestMode? Type157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageGenerateSd3RequestAspectRatio? Type158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageGenerateSd3RequestModel? Type159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageGenerateSd3RequestOutputFormat? Type160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageControlSketchRequest? Type161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageControlSketchRequestOutputFormat? Type162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageControlStructureRequest? Type163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageControlStructureRequestOutputFormat? Type164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageControlStyleRequest? Type165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageControlStyleRequestOutputFormat? Type166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageControlStyleTransferRequest? Type167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageControlStyleTransferRequestOutputFormat? Type168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.TextToImageAccept? Type169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.ImageToImageAccept? Type170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.UpscaleImageAccept? Type171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.MaskingAccept? Type172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.GetV2alphaGenerationStableImageUpscaleResultAccept? Type173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateV2alphaGenerationStableImageInpaintAccept? Type174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.GetResultsAccept? Type175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateAudioStableAudio2TextToAudioAccept? Type176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateAudioStableAudio2AudioToAudioAccept? Type177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateAudioStableAudio2InpaintAccept? Type178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateAudioStableAudioTextToAudioAccept? Type179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateAudioStableAudioAudioToAudioAccept? Type180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateAudioStableAudioInpaintAccept? Type181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.FetchAudioResultAccept? Type182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageUpscaleConservativeAccept? Type183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.GetStableImageUpscaleCreativeResultAccept? Type184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageUpscaleFastAccept? Type185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageEditEraseAccept? Type186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageEditInpaintAccept? Type187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageEditOutpaintAccept? Type188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageEditSearchAndReplaceAccept? Type189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageEditSearchAndRecolorAccept? Type190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageEditRemoveBackgroundAccept? Type191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageGenerateUltraAccept? Type192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageGenerateCoreAccept? Type193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageGenerateSd3Accept? Type194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageControlSketchAccept? Type195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageControlStructureAccept? Type196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageControlStyleAccept? Type197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageControlStyleTransferAccept? Type198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.ListFineTunesProfileStatus? Type199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::StabilityAI.Image>? Type200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.GetV2alphaGenerationStableImageUpscaleResultResponse? Type201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.GetV2alphaGenerationStableImageUpscaleResultResponseStatus? Type202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.GetResultsResponse? Type203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.GetResultsResponseStatus? Type204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.AnyOf<global::StabilityAI.ContentModerationResponse, global::StabilityAI.Error>? Type205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.FetchAudioResultResponse? Type206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.FetchAudioResultResponseStatus? Type207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.CreateStableImageUpscaleCreativeResponse? Type208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.GetStableImageUpscaleCreativeResultResponse? Type209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::StabilityAI.GetStableImageUpscaleCreativeResultResponseStatus? Type210 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<string>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::StabilityAI.TextPrompt>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::StabilityAI.OrganizationMembership>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::StabilityAI.Engine>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::StabilityAI.SignatureModelSummary>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::StabilityAI.SignatureModelFinding>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::StabilityAI.SignatureModelSample>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::StabilityAI.SignatureModelCheckpoint>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::StabilityAI.SignatureModelUpload>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::StabilityAI.SignatureModelUploadsRequestFile>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::StabilityAI.SignatureModelProfileRequestFile>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::StabilityAI.Image>? ListType11 { get; set; }
    }
}