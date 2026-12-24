using System;
using CloudinaryDotNet.Actions;
using NUnit.Framework;

namespace CloudinaryDotNet.Tests.AdminApi
{
    [TestFixture]
    public class GetResourceTest
    {
        private const string CommonJsonPrefix = @"
        {
          ""asset_id"": ""8abd06560fc75b3bbe80299b988035b0"",
          ""public_id"": ""REPLACE_PUBLIC_ID"",
          ""format"": ""jpg"",
          ""version"": 1739308959,
          ""resource_type"": ""image"",
          ""type"": ""upload"",
          ""created_at"": ""2025-02-11T21:22:39Z"",
          ""bytes"": 582249,
          ""width"": 1000,
          ""height"": 688,
          ""url"": ""http://res.cloudinary.com/demo/image/upload/v1739308959/REPLACE_PUBLIC_ID.jpg"",
          ""secure_url"": ""https://res.cloudinary.com/demo/image/upload/v1739308959/REPLACE_PUBLIC_ID.jpg"",
          ""moderation"": [
        ";

        private const string CommonJsonSuffix = @"
          ]
        }
        ";

        // "response" is an object containing "moderation_labels"
        private const string LabelsModerationBlock = @"
            {
              ""response"": {
                ""moderation_labels"": [
                  {
                    ""confidence"": 94.9907455444336,
                    ""name"": ""Suggestive"",
                    ""parent_name"": """"
                  },
                  {
                    ""confidence"": 94.9907455444336,
                    ""name"": ""Female Swimwear Or Underwear"",
                    ""parent_name"": ""Suggestive""
                  }
                ]
              },
              ""status"": ""rejected"",
              ""kind"": ""aws_rek"",
              ""updated_at"": ""2017-08-03T08:26:58Z""
            }
        ";

        // "response" is an array of objects (duplicates)
        private const string DuplicatesModerationBlock = @"
            {
              ""kind"": ""duplicate"",
              ""status"": ""rejected"",
              ""response"": [
                {
                  ""public_id"": ""duplicate_id"",
                  ""confidence"": 1.0
                }
              ],
              ""updated_at"": ""2025-02-07T08:30:29Z""
            }
        ";

        // OCR response with successful data array
        private const string SuccessfulOcrResponse = @"
        {
          ""asset_id"": ""8abd06560fc75b3bbe80299b988035b0"",
          ""public_id"": ""ocr_test_id"",
          ""format"": ""jpg"",
          ""info"": {
            ""ocr"": {
              ""adv_ocr"": {
                ""status"": ""complete"",
                ""data"": [
                  {}
                ]
              }
            }
          }
        }
        ";

        // OCR response with failed string error
        private const string FailedOcrResponse = @"
        {
          ""asset_id"": ""8abd06560fc75b3bbe80299b988035b0"",
          ""public_id"": ""ocr_failed_test_id"",
          ""format"": ""jpg"",
          ""info"": {
            ""ocr"": {
              ""adv_ocr"": {
                ""status"": ""failed"",
                ""data"": ""Failed to process request""
              }
            }
          }
        }
        ";

        // "created_at" and "last_updated.updated_at" share one date
        private const string DateResponse = @"
        {
          ""public_id"": ""date_test_id"",
          ""created_at"": ""REPLACE_DATE"",
          ""last_updated"": {
            ""updated_at"": ""REPLACE_DATE""
          }
        }
        ";

        [Test]
        public void TestGetResourceModerationResponse_WithLabels()
        {
            var responseData = CommonJsonPrefix
                .Replace("REPLACE_PUBLIC_ID", "mhor383ejnw0j6iokmlh")
                + LabelsModerationBlock
                + CommonJsonSuffix;

            var localCloudinaryMock = new MockedCloudinary(responseData);
            var result = localCloudinaryMock.GetResource("mhor383ejnw0j6iokmlh");

            Assert.NotNull(result);
            Assert.AreEqual("mhor383ejnw0j6iokmlh", result.PublicId);
            Assert.NotNull(result.Moderation);
            Assert.IsNotEmpty(result.Moderation);

            var firstModeration = result.Moderation[0];
            Assert.AreEqual("aws_rek", firstModeration.Kind);
            Assert.AreEqual(ModerationStatus.Rejected, firstModeration.Status);
            Assert.NotNull(firstModeration.Response.ModerationLabels);
            Assert.IsNotEmpty(firstModeration.Response.ModerationLabels);
            Assert.AreEqual("Suggestive", firstModeration.Response.ModerationLabels[0].Name);
            Assert.AreEqual(94.9907455444336f, firstModeration.Response.ModerationLabels[0].Confidence);
        }

        [Test]
        public void TestGetResourceModerationResponse_WithDuplicates()
        {
            var responseData = CommonJsonPrefix
                .Replace("REPLACE_PUBLIC_ID", "duplicate_id")
                + DuplicatesModerationBlock
                + CommonJsonSuffix;

            var localCloudinaryMock = new MockedCloudinary(responseData);
            var result = localCloudinaryMock.GetResource("duplicate_id");

            Assert.NotNull(result);
            Assert.AreEqual("duplicate_id", result.PublicId);
            Assert.NotNull(result.Moderation);
            Assert.IsNotEmpty(result.Moderation);

            var firstModeration = result.Moderation[0];
            Assert.AreEqual("duplicate", firstModeration.Kind);
            Assert.AreEqual(ModerationStatus.Rejected, firstModeration.Status);
            Assert.NotNull(firstModeration.Response.ModerationLabels);
            Assert.IsNotEmpty(firstModeration.Response.ModerationLabels);
            Assert.AreEqual("duplicate_id", firstModeration.Response.ModerationLabels[0].PublicId);
            Assert.AreEqual(1.0f, firstModeration.Response.ModerationLabels[0].Confidence);
        }

        [Test]
        public void TestGetResourceAdvOcr_WithSuccessfulData()
        {
            var localCloudinaryMock = new MockedCloudinary(SuccessfulOcrResponse);
            var result = localCloudinaryMock.GetResource("ocr_test_id");

            Assert.NotNull(result);
            Assert.AreEqual("ocr_test_id", result.PublicId);
            Assert.NotNull(result.Info);
            Assert.NotNull(result.Info.Ocr);
            Assert.NotNull(result.Info.Ocr.AdvOcr);
            Assert.AreEqual("complete", result.Info.Ocr.AdvOcr.Status);
            Assert.NotNull(result.Info.Ocr.AdvOcr.Data);
            Assert.AreEqual(1, result.Info.Ocr.AdvOcr.Data.Count);
            Assert.IsNull(result.Info.Ocr.AdvOcr.ErrorMessage);
        }

        [Test]
        public void TestGetResourceAdvOcr_WithFailedString()
        {
            var localCloudinaryMock = new MockedCloudinary(FailedOcrResponse);
            var result = localCloudinaryMock.GetResource("ocr_failed_test_id");

            Assert.NotNull(result);
            Assert.AreEqual("ocr_failed_test_id", result.PublicId);
            Assert.NotNull(result.Info);
            Assert.NotNull(result.Info.Ocr);
            Assert.NotNull(result.Info.Ocr.AdvOcr);
            Assert.AreEqual("failed", result.Info.Ocr.AdvOcr.Status);
            Assert.IsNull(result.Info.Ocr.AdvOcr.Data);
            Assert.AreEqual("Failed to process request", result.Info.Ocr.AdvOcr.ErrorMessage);
        }

        [Test]
        public void TestGetResourceCreatedBy_WithAllFields()
        {
            const string accessKey  = "123456789012345";
            const string customId   = "user@example.com";
            const string externalId = "abc123def456ghi789jkl012mno345";

            var responseData = GetIdentityResponse(
                @"{ ""access_key"": """ + accessKey + @""", ""custom_id"": """ + customId + @""", ""external_id"": """ + externalId + @""" }");

            var localCloudinaryMock = new MockedCloudinary(responseData);
            var result = localCloudinaryMock.GetResource("identity_test_id");

            Assert.IsNotNull(result.CreatedBy, "CreatedBy should not be null");
            Assert.AreEqual(accessKey,  result.CreatedBy.AccessKey);
            Assert.AreEqual(customId,   result.CreatedBy.CustomId);
            Assert.AreEqual(externalId, result.CreatedBy.ExternalId);

            Assert.IsNotNull(result.UploadedBy, "UploadedBy should not be null");
            Assert.AreEqual(accessKey,  result.UploadedBy.AccessKey);
            Assert.AreEqual(customId,   result.UploadedBy.CustomId);
            Assert.AreEqual(externalId, result.UploadedBy.ExternalId);
        }

        [Test]
        public void TestGetResourceCreatedBy_WithAccessKeyOnly()
        {
            const string accessKey = "987654321098765";

            var responseData = GetIdentityResponse(@"{ ""access_key"": """ + accessKey + @""" }");

            var localCloudinaryMock = new MockedCloudinary(responseData);
            var result = localCloudinaryMock.GetResource("identity_test_id");

            Assert.AreEqual(accessKey, result.CreatedBy.AccessKey);
            Assert.IsNull(result.CreatedBy.CustomId);
            Assert.IsNull(result.CreatedBy.ExternalId);
        }

        [Test]
        public void TestGetResourceCreatedBy_WithoutIdentity()
        {
            var responseData = CommonJsonPrefix
                .Replace("REPLACE_PUBLIC_ID", "identity_test_id")
                + CommonJsonSuffix;

            var localCloudinaryMock = new MockedCloudinary(responseData);
            var result = localCloudinaryMock.GetResource("identity_test_id");

            Assert.IsNull(result.CreatedBy);
            Assert.IsNull(result.UploadedBy);
        }

        private static string GetIdentityResponse(string identityJson)
        {
            return @"
            {
              ""public_id"": ""identity_test_id"",
              ""created_at"": ""2025-02-11T21:22:39Z"",
              ""created_by"": " + identityJson + @",
              ""uploaded_by"": " + identityJson + @"
            }";
        }

        [TestCase("2025-03-01T10:00:00Z")]
        [TestCase("2025-03-01T10:00:00+00:00")]
        [TestCase("2025-03-01T12:00:00+02:00")]
        public void TestGetResourceCreatedAt_IsUtcInEveryOffset(string date)
        {
            var localCloudinaryMock = new MockedCloudinary(DateResponse.Replace("REPLACE_DATE", date));
            var result = localCloudinaryMock.GetResource("date_test_id");

            Assert.AreEqual("03/01/2025 10:00:00", result.CreatedAt);
        }

        [TestCase("2025-03-01T10:00:00Z")]
        [TestCase("2025-03-01T10:00:00+00:00")]
        [TestCase("2025-03-01T12:00:00+02:00")]
        public void TestGetResourceLastUpdated_IsUtcInEveryOffset(string date)
        {
            var localCloudinaryMock = new MockedCloudinary(DateResponse.Replace("REPLACE_DATE", date));
            var result = localCloudinaryMock.GetResource("date_test_id");

            Assert.AreEqual(DateTimeKind.Utc, result.LastUpdated.UpdatedAt.Kind);
            Assert.AreEqual(new DateTime(2025, 3, 1, 10, 0, 0, DateTimeKind.Utc), result.LastUpdated.UpdatedAt);
        }

        [TestCase("2025-03-01T10:00:00Z")]
        [TestCase("2025-03-01T10:00:00+00:00")]
        [TestCase("2025-03-01T12:00:00+02:00")]
        public void TestGetResourceJsonObj_IsUtcInEveryOffset(string date)
        {
            var localCloudinaryMock = new MockedCloudinary(DateResponse.Replace("REPLACE_DATE", date));
            var result = localCloudinaryMock.GetResource("date_test_id");

            var createdAt = (DateTime)result.JsonObj["created_at"];

            Assert.AreEqual(DateTimeKind.Utc, createdAt.Kind);
            Assert.AreEqual(new DateTime(2025, 3, 1, 10, 0, 0, DateTimeKind.Utc), createdAt);
        }
    }
}
