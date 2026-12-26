/*
 * XipSign API
 *
 * The version of the OpenAPI document: 2026-09-26
 */


using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using XipHub.XipSign.Sdk.Client;
using XipHub.XipSign.Sdk.Model;

namespace XipHub.XipSign.Sdk.Api
{

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IXipSignApiSync : IApiAccessor
    {
        #region Synchronous Operations
        /// <summary>
        /// Convert a document to a PDF
        /// </summary>
        /// <remarks>
        /// Turns a file into a PDF and answers it as an envelope's document, to send as documents[0] of the create request. The name's extension says the format, one of .doc .docx .docm .dot .dotx .dotm .rtf .txt .htm .html .wpd .xls .xlsx .xlsm .csv .ppt .pptx .pptm .pps .ppsx .pot .potx .jpg .jpeg .png .gif .bmp .tif .tiff, and the bytes must be of that kind. The file and the PDF are each at most 25 MiB, which the request and the answer hold as base64. The answer's name is the file's with .pdf in place of its extension. A request sent again converts again. The envelope's document is XipSign's copy of this PDF: place the fields by position on its pages.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        ConvertedDocument ConvertDocument(ConvertDocument convertDocument);

        /// <summary>
        /// Convert a document to a PDF
        /// </summary>
        /// <remarks>
        /// Turns a file into a PDF and answers it as an envelope's document, to send as documents[0] of the create request. The name's extension says the format, one of .doc .docx .docm .dot .dotx .dotm .rtf .txt .htm .html .wpd .xls .xlsx .xlsm .csv .ppt .pptx .pptm .pps .ppsx .pot .potx .jpg .jpeg .png .gif .bmp .tif .tiff, and the bytes must be of that kind. The file and the PDF are each at most 25 MiB, which the request and the answer hold as base64. The answer's name is the file's with .pdf in place of its extension. A request sent again converts again. The envelope's document is XipSign's copy of this PDF: place the fields by position on its pages.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        ApiResponse<ConvertedDocument> ConvertDocumentWithHttpInfo(ConvertDocument convertDocument);
        /// <remarks>
        /// Reads each document from its url once and keeps it: an https link on a public host, answering 200 with a PDF of at most 25 MiB whose SHA-256 is sha256. XipSign keeps its own copy of the document, which the signer is shown and which is sealed: the envelope's documents give that copy's size_bytes and sha256. A document is at most 2000 pages. One XipSign does not take answers invalid_request, whose details give its place as document and a reason: unreadable, signed, too_many_pages. Send the person to prepare_url, which opens the draft in the web app for sender_email, signed in and a member of the key's org: the first time before expires_at, and for that person alone after. The envelope they send has the draft's id and the key's mode, so getEnvelope and getSealedCopy read it and the org's webhooks of that mode are told of it. An org's drafts are limited: past the limit the answer is rate_limit_exceeded, with Retry-After. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id, prepare_url null.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        DraftCreated CreateDraft(string idempotencyKey, CreateDraft createDraft);

        /// <summary>
        /// Create a draft
        /// </summary>
        /// <remarks>
        /// Reads each document from its url once and keeps it: an https link on a public host, answering 200 with a PDF of at most 25 MiB whose SHA-256 is sha256. XipSign keeps its own copy of the document, which the signer is shown and which is sealed: the envelope's documents give that copy's size_bytes and sha256. A document is at most 2000 pages. One XipSign does not take answers invalid_request, whose details give its place as document and a reason: unreadable, signed, too_many_pages. Send the person to prepare_url, which opens the draft in the web app for sender_email, signed in and a member of the key's org: the first time before expires_at, and for that person alone after. The envelope they send has the draft's id and the key's mode, so getEnvelope and getSealedCopy read it and the org's webhooks of that mode are told of it. An org's drafts are limited: past the limit the answer is rate_limit_exceeded, with Retry-After. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id, prepare_url null.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        ApiResponse<DraftCreated> CreateDraftWithHttpInfo(string idempotencyKey, CreateDraft createDraft);
        /// <remarks>
        /// The document is at most 25 MiB, which the request holds as base64. XipSign keeps its own copy of the document, which the signer is shown and which is sealed: the envelope's documents give that copy's size_bytes and sha256. A document is at most 2000 pages. One XipSign does not take answers invalid_request, whose details give its place as document and a reason: unreadable, signed, too_many_pages. A field with shown_when shows only while the checkbox it names, by its place in fields from 1, is checked where checked is true, or is not checked where checked is false: the checkbox is another field of the same recipient and has no shown_when of its own. A field that is not showing needs no value and is not in the sealed copy. A value given to a field that the sender's own checkbox keeps from ever showing answers invalid_request. A field of kind attachment asks its signer for one file, a PDF, JPG or PNG of at most 100 pages, in the words of its label where it has one, and an envelope holds at most 5 of them. The pages of each attached file follow the documents' in the sealed copy, before its certificate of completion. An org's envelopes are limited, and so are those to one address, counted for each recipient whose mail reaches it, the recipient's own and the host's of a signer in person: past a limit the answer is rate_limit_exceeded, with Retry-After. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        EnvelopeCreated CreateEnvelope(string idempotencyKey, CreateEnvelope createEnvelope);

        /// <summary>
        /// Create an envelope
        /// </summary>
        /// <remarks>
        /// The document is at most 25 MiB, which the request holds as base64. XipSign keeps its own copy of the document, which the signer is shown and which is sealed: the envelope's documents give that copy's size_bytes and sha256. A document is at most 2000 pages. One XipSign does not take answers invalid_request, whose details give its place as document and a reason: unreadable, signed, too_many_pages. A field with shown_when shows only while the checkbox it names, by its place in fields from 1, is checked where checked is true, or is not checked where checked is false: the checkbox is another field of the same recipient and has no shown_when of its own. A field that is not showing needs no value and is not in the sealed copy. A value given to a field that the sender's own checkbox keeps from ever showing answers invalid_request. A field of kind attachment asks its signer for one file, a PDF, JPG or PNG of at most 100 pages, in the words of its label where it has one, and an envelope holds at most 5 of them. The pages of each attached file follow the documents' in the sealed copy, before its certificate of completion. An org's envelopes are limited, and so are those to one address, counted for each recipient whose mail reaches it, the recipient's own and the host's of a signer in person: past a limit the answer is rate_limit_exceeded, with Retry-After. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        ApiResponse<EnvelopeCreated> CreateEnvelopeWithHttpInfo(string idempotencyKey, CreateEnvelope createEnvelope);
        /// <remarks>
        /// Creates an envelope from a template of the key's org, with the template's document, fields and signing order. recipients holds one person for each of the template's roles, in the template's order, and each signs, approves or gets a copy as the role in their place does. A role that signs in person takes its host's address in host_email, and no other role takes one. Any other template answers not_found. An org's envelopes are limited, and so are those to one recipient's address: past a limit the answer is rate_limit_exceeded, with Retry-After. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        EnvelopeCreated CreateEnvelopeFromTemplate(string id, string idempotencyKey, CreateEnvelopeFromTemplate createEnvelopeFromTemplate);

        /// <summary>
        /// Create an envelope from a template
        /// </summary>
        /// <remarks>
        /// Creates an envelope from a template of the key's org, with the template's document, fields and signing order. recipients holds one person for each of the template's roles, in the template's order, and each signs, approves or gets a copy as the role in their place does. A role that signs in person takes its host's address in host_email, and no other role takes one. Any other template answers not_found. An org's envelopes are limited, and so are those to one recipient's address: past a limit the answer is rate_limit_exceeded, with Retry-After. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        ApiResponse<EnvelopeCreated> CreateEnvelopeFromTemplateWithHttpInfo(string id, string idempotencyKey, CreateEnvelopeFromTemplate createEnvelopeFromTemplate);
        /// <remarks>
        /// Makes a session for a signer whose turn has come, in an envelope that is open, and answers with the embed_url to frame at origin: it opens once, until expires_at. A signer who signs in person, whose recipient names a host_email, has no signing session: the host's link opens their page, and the request answers invalid_request. At most 50 sessions are made for a signer in an envelope; past that, 409 conflict. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id, embed_url null. At each end it shows, the frame posts {\"type\":\"xipsign.signing.ended\",\"session_id\",\"envelope_id\",\"outcome\"} to window.parent, targeted at origin, with outcome one of signed, approved, declined, handed_off, expired, closed, not_your_turn, code_locked, gone, envelope_id null on gone. Check the message's origin and its source frame, and take the signed webhook as the outcome: the message carries no proof.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        SigningSession CreateSigningSession(string id, string idempotencyKey, CreateSigningSession createSigningSession);

        /// <summary>
        /// Create a signing session
        /// </summary>
        /// <remarks>
        /// Makes a session for a signer whose turn has come, in an envelope that is open, and answers with the embed_url to frame at origin: it opens once, until expires_at. A signer who signs in person, whose recipient names a host_email, has no signing session: the host's link opens their page, and the request answers invalid_request. At most 50 sessions are made for a signer in an envelope; past that, 409 conflict. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id, embed_url null. At each end it shows, the frame posts {\"type\":\"xipsign.signing.ended\",\"session_id\",\"envelope_id\",\"outcome\"} to window.parent, targeted at origin, with outcome one of signed, approved, declined, handed_off, expired, closed, not_your_turn, code_locked, gone, envelope_id null on gone. Check the message's origin and its source frame, and take the signed webhook as the outcome: the message carries no proof.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        ApiResponse<SigningSession> CreateSigningSessionWithHttpInfo(string id, string idempotencyKey, CreateSigningSession createSigningSession);
        /// <summary>
        /// Add a webhook
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key. The webhook is sent the events it names, of the live envelopes of the organization the app was connected in. A person's app holds at most 50 webhooks; past that, 409 conflict. A webhook is removed when the app is disconnected or the person leaves the organization, and when its address answers 410. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id, secret null.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        WebhookCreated CreateWebhook(string idempotencyKey, CreateWebhook createWebhook);

        /// <summary>
        /// Add a webhook
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key. The webhook is sent the events it names, of the live envelopes of the organization the app was connected in. A person's app holds at most 50 webhooks; past that, 409 conflict. A webhook is removed when the app is disconnected or the person leaves the organization, and when its address answers 410. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id, secret null.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        ApiResponse<WebhookCreated> CreateWebhookWithHttpInfo(string idempotencyKey, CreateWebhook createWebhook);
        /// <summary>
        /// Remove a webhook
        /// </summary>
        /// <remarks>
        /// Takes the access token of the app that added the webhook.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        void DeleteWebhook(string id);

        /// <summary>
        /// Remove a webhook
        /// </summary>
        /// <remarks>
        /// Takes the access token of the app that added the webhook.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <returns>ApiResponse of Object(void)</returns>
        ApiResponse<Object> DeleteWebhookWithHttpInfo(string id);
        /// <summary>
        /// Retrieve the connection
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        Connection GetConnection();

        /// <summary>
        /// Retrieve the connection
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        ApiResponse<Connection> GetConnectionWithHttpInfo();
        /// <summary>
        /// Retrieve an envelope
        /// </summary>
        /// <remarks>
        /// Reads an envelope of the key's org and environment. Any other envelope answers not_found. An envelope every signer has signed and every approver has approved is signed until its seal is made, and completed after; with a signer or an approver still to act it is sent. A recipient's status can end handed_off, where a signer or an approver passed their turn to another person: handed_off_to names that person, who is a recipient of their own with the same order, so two recipients can share one order, and an envelope can hold more recipients than the request that made it named. While it is signed, seal_failure holds the code and the time of the last try that did not finish, and is null before one fails and once it is completed; XipSign tries again. The codes: credential_unconfigured, no signing key is set for the environment of the envelope; signer_unavailable, the signing key did not answer; signer_certificate_invalid, the signing certificate cannot be used; timestamp_missing, no timestamp was given; timestamp_invalid, a timestamp given did not verify; signature_invalid, the signature did not verify; signature_too_large, the signature did not fit in the file; document_altered, the sealed file did not begin with the file sealed; document_unreadable, the document is not a readable PDF; document_missing, the stored document is missing or is not the one recorded; storage_unavailable, the document store did not answer; ledger_unverified, the envelope's record did not verify; fields_mismatch, a field's value is not the one the record holds; final_document_invalid, the final document cannot be drawn. Once it is completed, sealed_copy holds the size, the SHA-256 and the time of its sealed copy, and is null before.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        Envelope GetEnvelope(string id);

        /// <summary>
        /// Retrieve an envelope
        /// </summary>
        /// <remarks>
        /// Reads an envelope of the key's org and environment. Any other envelope answers not_found. An envelope every signer has signed and every approver has approved is signed until its seal is made, and completed after; with a signer or an approver still to act it is sent. A recipient's status can end handed_off, where a signer or an approver passed their turn to another person: handed_off_to names that person, who is a recipient of their own with the same order, so two recipients can share one order, and an envelope can hold more recipients than the request that made it named. While it is signed, seal_failure holds the code and the time of the last try that did not finish, and is null before one fails and once it is completed; XipSign tries again. The codes: credential_unconfigured, no signing key is set for the environment of the envelope; signer_unavailable, the signing key did not answer; signer_certificate_invalid, the signing certificate cannot be used; timestamp_missing, no timestamp was given; timestamp_invalid, a timestamp given did not verify; signature_invalid, the signature did not verify; signature_too_large, the signature did not fit in the file; document_altered, the sealed file did not begin with the file sealed; document_unreadable, the document is not a readable PDF; document_missing, the stored document is missing or is not the one recorded; storage_unavailable, the document store did not answer; ledger_unverified, the envelope's record did not verify; fields_mismatch, a field's value is not the one the record holds; final_document_invalid, the final document cannot be drawn. Once it is completed, sealed_copy holds the size, the SHA-256 and the time of its sealed copy, and is null before.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        ApiResponse<Envelope> GetEnvelopeWithHttpInfo(string id);
        /// <summary>
        /// Retrieve an envelope's sealed copy
        /// </summary>
        /// <remarks>
        /// Answers a link to download the sealed copy of a completed envelope of the key's org and environment, with its size_bytes and sha256, which the downloaded file is checked against. The file is one PDF: the signed document, then the pages of any file a signer attached, then its certificate of completion as its last pages. The link is good until expires_at and stops at once if the key is revoked. An envelope that is not completed answers conflict, and any other answers not_found.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        SealedCopyDownload GetSealedCopy(string id);

        /// <summary>
        /// Retrieve an envelope's sealed copy
        /// </summary>
        /// <remarks>
        /// Answers a link to download the sealed copy of a completed envelope of the key's org and environment, with its size_bytes and sha256, which the downloaded file is checked against. The file is one PDF: the signed document, then the pages of any file a signer attached, then its certificate of completion as its last pages. The link is good until expires_at and stops at once if the key is revoked. An envelope that is not completed answers conflict, and any other answers not_found.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        ApiResponse<SealedCopyDownload> GetSealedCopyWithHttpInfo(string id);
        /// <summary>
        /// Retrieve an envelope waiting on the person
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key, and answers only while the app holds a signing limit the person approved: without one, 403 signing_limit_required. The envelopes are those sent to the address the person proved when they approved the limit, from any sender, that are open and wait on the person's signature now. An envelope whose org asks for an emailed code is not among them. Reads one with its documents and the fields the person fills; any other envelope answers not_found. Its filled member holds what the sender and the signers who have signed already filled in on the documents, a signature or initials given as the signer's name and a hash, and an attached file by its name alone. The linked files do not show these, so show them to the person before they sign; the envelope's ledger records them as shown through the app. A field the sender tied to a checkbox of the person's with shown_when, whose field_id is the checkbox's field ID, shows only while that checkbox is checked where checked is true, or is not checked where checked is false: a field that does not show takes no entry. Each document has a link on the files host, and reading its bytes through the link is recorded in the envelope's ledger as a view made through the app, naming the app and the limit.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        SigningRequest GetSigningRequest(string id);

        /// <summary>
        /// Retrieve an envelope waiting on the person
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key, and answers only while the app holds a signing limit the person approved: without one, 403 signing_limit_required. The envelopes are those sent to the address the person proved when they approved the limit, from any sender, that are open and wait on the person's signature now. An envelope whose org asks for an emailed code is not among them. Reads one with its documents and the fields the person fills; any other envelope answers not_found. Its filled member holds what the sender and the signers who have signed already filled in on the documents, a signature or initials given as the signer's name and a hash, and an attached file by its name alone. The linked files do not show these, so show them to the person before they sign; the envelope's ledger records them as shown through the app. A field the sender tied to a checkbox of the person's with shown_when, whose field_id is the checkbox's field ID, shows only while that checkbox is checked where checked is true, or is not checked where checked is false: a field that does not show takes no entry. Each document has a link on the files host, and reading its bytes through the link is recorded in the envelope's ledger as a view made through the app, naming the app and the limit.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        ApiResponse<SigningRequest> GetSigningRequestWithHttpInfo(string id);
        /// <remarks>
        /// Lists the envelopes of the key's org and environment. Newest first, 20 a page where limit is not sent. starting_after takes a page's next_cursor and ending_before its previous_cursor, with the same state and search.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        EnvelopePage ListEnvelopes(string state = default, string startingAfter = default, string endingBefore = default, int? limit = default);

        /// <summary>
        /// List envelopes
        /// </summary>
        /// <remarks>
        /// Lists the envelopes of the key's org and environment. Newest first, 20 a page where limit is not sent. starting_after takes a page's next_cursor and ending_before its previous_cursor, with the same state and search.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        ApiResponse<EnvelopePage> ListEnvelopesWithHttpInfo(string state = default, string startingAfter = default, string endingBefore = default, int? limit = default);
        /// <summary>
        /// List the envelopes waiting on the person
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key, and answers only while the app holds a signing limit the person approved: without one, 403 signing_limit_required. The envelopes are those sent to the address the person proved when they approved the limit, from any sender, that are open and wait on the person's signature now. An envelope whose org asks for an emailed code is not among them.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        SigningRequestPage ListSigningRequests(string startingAfter = default, string endingBefore = default, int? limit = default);

        /// <summary>
        /// List the envelopes waiting on the person
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key, and answers only while the app holds a signing limit the person approved: without one, 403 signing_limit_required. The envelopes are those sent to the address the person proved when they approved the limit, from any sender, that are open and wait on the person's signature now. An envelope whose org asks for an emailed code is not among them.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        ApiResponse<SigningRequestPage> ListSigningRequestsWithHttpInfo(string startingAfter = default, string endingBefore = default, int? limit = default);
        /// <remarks>
        /// Finds the envelopes of the key's org and environment whose title, or a recipient's name or email address, holds q, in any case. Newest first, 20 a page where limit is not sent. starting_after takes a page's next_cursor and ending_before its previous_cursor, with the same state and search.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        EnvelopePage SearchEnvelopes(SearchEnvelopes searchEnvelopes);

        /// <summary>
        /// Search envelopes
        /// </summary>
        /// <remarks>
        /// Finds the envelopes of the key's org and environment whose title, or a recipient's name or email address, holds q, in any case. Newest first, 20 a page where limit is not sent. starting_after takes a page's next_cursor and ending_before its previous_cursor, with the same state and search.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        ApiResponse<EnvelopePage> SearchEnvelopesWithHttpInfo(SearchEnvelopes searchEnvelopes);
        /// <summary>
        /// Sign the envelope as the person
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key, and answers only while the app holds a signing limit the person approved: without one, 403 signing_limit_required. The envelopes are those sent to the address the person proved when they approved the limit, from any sender, that are open and wait on the person's signature now. An envelope whose org asks for an emailed code is not among them. Signs the person's turn on one: XipSign types the name the sender gave the recipient as the signature, and as the initials where the envelope has an initials field, so no mark is sent. Exactly one of instruction and reference is required: the text of what the person told the app, or the app's own reference to it, which the record keeps with the app and the limit. An envelope that is not the person's to sign now answers not_found, a name the typed signature cannot draw answers mark_invalid, a field the person must fill and the request leaves empty answers field_value_required, and an entry that does not fit its field answers field_entry_invalid, each recording nothing. A field the sender tied to a checkbox of the person's with shown_when, whose field_id is the checkbox's field ID, shows only while that checkbox is checked where checked is true, or is not checked where checked is false: a field that does not show needs no value, and an entry for one answers field_entry_invalid. A field of kind attachment takes its file on XipSign's page alone, so a turn where one shows is signed there: the request answers field_value_required, recording nothing. A request sent again within 24 hours with the same Idempotency-Key is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        Signed SignSigningRequest(string id, string idempotencyKey, SignSigningRequest signSigningRequest);

        /// <summary>
        /// Sign the envelope as the person
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key, and answers only while the app holds a signing limit the person approved: without one, 403 signing_limit_required. The envelopes are those sent to the address the person proved when they approved the limit, from any sender, that are open and wait on the person's signature now. An envelope whose org asks for an emailed code is not among them. Signs the person's turn on one: XipSign types the name the sender gave the recipient as the signature, and as the initials where the envelope has an initials field, so no mark is sent. Exactly one of instruction and reference is required: the text of what the person told the app, or the app's own reference to it, which the record keeps with the app and the limit. An envelope that is not the person's to sign now answers not_found, a name the typed signature cannot draw answers mark_invalid, a field the person must fill and the request leaves empty answers field_value_required, and an entry that does not fit its field answers field_entry_invalid, each recording nothing. A field the sender tied to a checkbox of the person's with shown_when, whose field_id is the checkbox's field ID, shows only while that checkbox is checked where checked is true, or is not checked where checked is false: a field that does not show needs no value, and an entry for one answers field_entry_invalid. A field of kind attachment takes its file on XipSign's page alone, so a turn where one shows is signed there: the request answers field_value_required, recording nothing. A request sent again within 24 hours with the same Idempotency-Key is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        ApiResponse<Signed> SignSigningRequestWithHttpInfo(string id, string idempotencyKey, SignSigningRequest signSigningRequest);
        /// <remarks>
        /// A request sent again within 24 hours with the same Idempotency-Key is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        EnvelopeVoided VoidEnvelope(string id, string idempotencyKey);

        /// <summary>
        /// Void an envelope
        /// </summary>
        /// <remarks>
        /// A request sent again within 24 hours with the same Idempotency-Key is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        ApiResponse<EnvelopeVoided> VoidEnvelopeWithHttpInfo(string id, string idempotencyKey);
        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IXipSignApiAsync : IApiAccessor
    {
        #region Asynchronous Operations
        /// <summary>
        /// Convert a document to a PDF
        /// </summary>
        /// <remarks>
        /// Turns a file into a PDF and answers it as an envelope's document, to send as documents[0] of the create request. The name's extension says the format, one of .doc .docx .docm .dot .dotx .dotm .rtf .txt .htm .html .wpd .xls .xlsx .xlsm .csv .ppt .pptx .pptm .pps .ppsx .pot .potx .jpg .jpeg .png .gif .bmp .tif .tiff, and the bytes must be of that kind. The file and the PDF are each at most 25 MiB, which the request and the answer hold as base64. The answer's name is the file's with .pdf in place of its extension. A request sent again converts again. The envelope's document is XipSign's copy of this PDF: place the fields by position on its pages.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        System.Threading.Tasks.Task<ConvertedDocument> ConvertDocumentAsync(ConvertDocument convertDocument, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Convert a document to a PDF
        /// </summary>
        /// <remarks>
        /// Turns a file into a PDF and answers it as an envelope's document, to send as documents[0] of the create request. The name's extension says the format, one of .doc .docx .docm .dot .dotx .dotm .rtf .txt .htm .html .wpd .xls .xlsx .xlsm .csv .ppt .pptx .pptm .pps .ppsx .pot .potx .jpg .jpeg .png .gif .bmp .tif .tiff, and the bytes must be of that kind. The file and the PDF are each at most 25 MiB, which the request and the answer hold as base64. The answer's name is the file's with .pdf in place of its extension. A request sent again converts again. The envelope's document is XipSign's copy of this PDF: place the fields by position on its pages.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        System.Threading.Tasks.Task<ApiResponse<ConvertedDocument>> ConvertDocumentWithHttpInfoAsync(ConvertDocument convertDocument, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a draft
        /// </summary>
        /// <remarks>
        /// Reads each document from its url once and keeps it: an https link on a public host, answering 200 with a PDF of at most 25 MiB whose SHA-256 is sha256. XipSign keeps its own copy of the document, which the signer is shown and which is sealed: the envelope's documents give that copy's size_bytes and sha256. A document is at most 2000 pages. One XipSign does not take answers invalid_request, whose details give its place as document and a reason: unreadable, signed, too_many_pages. Send the person to prepare_url, which opens the draft in the web app for sender_email, signed in and a member of the key's org: the first time before expires_at, and for that person alone after. The envelope they send has the draft's id and the key's mode, so getEnvelope and getSealedCopy read it and the org's webhooks of that mode are told of it. An org's drafts are limited: past the limit the answer is rate_limit_exceeded, with Retry-After. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id, prepare_url null.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        System.Threading.Tasks.Task<DraftCreated> CreateDraftAsync(string idempotencyKey, CreateDraft createDraft, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a draft
        /// </summary>
        /// <remarks>
        /// Reads each document from its url once and keeps it: an https link on a public host, answering 200 with a PDF of at most 25 MiB whose SHA-256 is sha256. XipSign keeps its own copy of the document, which the signer is shown and which is sealed: the envelope's documents give that copy's size_bytes and sha256. A document is at most 2000 pages. One XipSign does not take answers invalid_request, whose details give its place as document and a reason: unreadable, signed, too_many_pages. Send the person to prepare_url, which opens the draft in the web app for sender_email, signed in and a member of the key's org: the first time before expires_at, and for that person alone after. The envelope they send has the draft's id and the key's mode, so getEnvelope and getSealedCopy read it and the org's webhooks of that mode are told of it. An org's drafts are limited: past the limit the answer is rate_limit_exceeded, with Retry-After. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id, prepare_url null.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        System.Threading.Tasks.Task<ApiResponse<DraftCreated>> CreateDraftWithHttpInfoAsync(string idempotencyKey, CreateDraft createDraft, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create an envelope
        /// </summary>
        /// <remarks>
        /// The document is at most 25 MiB, which the request holds as base64. XipSign keeps its own copy of the document, which the signer is shown and which is sealed: the envelope's documents give that copy's size_bytes and sha256. A document is at most 2000 pages. One XipSign does not take answers invalid_request, whose details give its place as document and a reason: unreadable, signed, too_many_pages. A field with shown_when shows only while the checkbox it names, by its place in fields from 1, is checked where checked is true, or is not checked where checked is false: the checkbox is another field of the same recipient and has no shown_when of its own. A field that is not showing needs no value and is not in the sealed copy. A value given to a field that the sender's own checkbox keeps from ever showing answers invalid_request. A field of kind attachment asks its signer for one file, a PDF, JPG or PNG of at most 100 pages, in the words of its label where it has one, and an envelope holds at most 5 of them. The pages of each attached file follow the documents' in the sealed copy, before its certificate of completion. An org's envelopes are limited, and so are those to one address, counted for each recipient whose mail reaches it, the recipient's own and the host's of a signer in person: past a limit the answer is rate_limit_exceeded, with Retry-After. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        System.Threading.Tasks.Task<EnvelopeCreated> CreateEnvelopeAsync(string idempotencyKey, CreateEnvelope createEnvelope, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create an envelope
        /// </summary>
        /// <remarks>
        /// The document is at most 25 MiB, which the request holds as base64. XipSign keeps its own copy of the document, which the signer is shown and which is sealed: the envelope's documents give that copy's size_bytes and sha256. A document is at most 2000 pages. One XipSign does not take answers invalid_request, whose details give its place as document and a reason: unreadable, signed, too_many_pages. A field with shown_when shows only while the checkbox it names, by its place in fields from 1, is checked where checked is true, or is not checked where checked is false: the checkbox is another field of the same recipient and has no shown_when of its own. A field that is not showing needs no value and is not in the sealed copy. A value given to a field that the sender's own checkbox keeps from ever showing answers invalid_request. A field of kind attachment asks its signer for one file, a PDF, JPG or PNG of at most 100 pages, in the words of its label where it has one, and an envelope holds at most 5 of them. The pages of each attached file follow the documents' in the sealed copy, before its certificate of completion. An org's envelopes are limited, and so are those to one address, counted for each recipient whose mail reaches it, the recipient's own and the host's of a signer in person: past a limit the answer is rate_limit_exceeded, with Retry-After. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        System.Threading.Tasks.Task<ApiResponse<EnvelopeCreated>> CreateEnvelopeWithHttpInfoAsync(string idempotencyKey, CreateEnvelope createEnvelope, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create an envelope from a template
        /// </summary>
        /// <remarks>
        /// Creates an envelope from a template of the key's org, with the template's document, fields and signing order. recipients holds one person for each of the template's roles, in the template's order, and each signs, approves or gets a copy as the role in their place does. A role that signs in person takes its host's address in host_email, and no other role takes one. Any other template answers not_found. An org's envelopes are limited, and so are those to one recipient's address: past a limit the answer is rate_limit_exceeded, with Retry-After. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        System.Threading.Tasks.Task<EnvelopeCreated> CreateEnvelopeFromTemplateAsync(string id, string idempotencyKey, CreateEnvelopeFromTemplate createEnvelopeFromTemplate, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create an envelope from a template
        /// </summary>
        /// <remarks>
        /// Creates an envelope from a template of the key's org, with the template's document, fields and signing order. recipients holds one person for each of the template's roles, in the template's order, and each signs, approves or gets a copy as the role in their place does. A role that signs in person takes its host's address in host_email, and no other role takes one. Any other template answers not_found. An org's envelopes are limited, and so are those to one recipient's address: past a limit the answer is rate_limit_exceeded, with Retry-After. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        System.Threading.Tasks.Task<ApiResponse<EnvelopeCreated>> CreateEnvelopeFromTemplateWithHttpInfoAsync(string id, string idempotencyKey, CreateEnvelopeFromTemplate createEnvelopeFromTemplate, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a signing session
        /// </summary>
        /// <remarks>
        /// Makes a session for a signer whose turn has come, in an envelope that is open, and answers with the embed_url to frame at origin: it opens once, until expires_at. A signer who signs in person, whose recipient names a host_email, has no signing session: the host's link opens their page, and the request answers invalid_request. At most 50 sessions are made for a signer in an envelope; past that, 409 conflict. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id, embed_url null. At each end it shows, the frame posts {\"type\":\"xipsign.signing.ended\",\"session_id\",\"envelope_id\",\"outcome\"} to window.parent, targeted at origin, with outcome one of signed, approved, declined, handed_off, expired, closed, not_your_turn, code_locked, gone, envelope_id null on gone. Check the message's origin and its source frame, and take the signed webhook as the outcome: the message carries no proof.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        System.Threading.Tasks.Task<SigningSession> CreateSigningSessionAsync(string id, string idempotencyKey, CreateSigningSession createSigningSession, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a signing session
        /// </summary>
        /// <remarks>
        /// Makes a session for a signer whose turn has come, in an envelope that is open, and answers with the embed_url to frame at origin: it opens once, until expires_at. A signer who signs in person, whose recipient names a host_email, has no signing session: the host's link opens their page, and the request answers invalid_request. At most 50 sessions are made for a signer in an envelope; past that, 409 conflict. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id, embed_url null. At each end it shows, the frame posts {\"type\":\"xipsign.signing.ended\",\"session_id\",\"envelope_id\",\"outcome\"} to window.parent, targeted at origin, with outcome one of signed, approved, declined, handed_off, expired, closed, not_your_turn, code_locked, gone, envelope_id null on gone. Check the message's origin and its source frame, and take the signed webhook as the outcome: the message carries no proof.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        System.Threading.Tasks.Task<ApiResponse<SigningSession>> CreateSigningSessionWithHttpInfoAsync(string id, string idempotencyKey, CreateSigningSession createSigningSession, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Add a webhook
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key. The webhook is sent the events it names, of the live envelopes of the organization the app was connected in. A person's app holds at most 50 webhooks; past that, 409 conflict. A webhook is removed when the app is disconnected or the person leaves the organization, and when its address answers 410. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id, secret null.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        System.Threading.Tasks.Task<WebhookCreated> CreateWebhookAsync(string idempotencyKey, CreateWebhook createWebhook, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Add a webhook
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key. The webhook is sent the events it names, of the live envelopes of the organization the app was connected in. A person's app holds at most 50 webhooks; past that, 409 conflict. A webhook is removed when the app is disconnected or the person leaves the organization, and when its address answers 410. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id, secret null.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        System.Threading.Tasks.Task<ApiResponse<WebhookCreated>> CreateWebhookWithHttpInfoAsync(string idempotencyKey, CreateWebhook createWebhook, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Remove a webhook
        /// </summary>
        /// <remarks>
        /// Takes the access token of the app that added the webhook.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        System.Threading.Tasks.Task DeleteWebhookAsync(string id, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Remove a webhook
        /// </summary>
        /// <remarks>
        /// Takes the access token of the app that added the webhook.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        System.Threading.Tasks.Task<ApiResponse<Object>> DeleteWebhookWithHttpInfoAsync(string id, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Retrieve the connection
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        System.Threading.Tasks.Task<Connection> GetConnectionAsync(System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieve the connection
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        System.Threading.Tasks.Task<ApiResponse<Connection>> GetConnectionWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Retrieve an envelope
        /// </summary>
        /// <remarks>
        /// Reads an envelope of the key's org and environment. Any other envelope answers not_found. An envelope every signer has signed and every approver has approved is signed until its seal is made, and completed after; with a signer or an approver still to act it is sent. A recipient's status can end handed_off, where a signer or an approver passed their turn to another person: handed_off_to names that person, who is a recipient of their own with the same order, so two recipients can share one order, and an envelope can hold more recipients than the request that made it named. While it is signed, seal_failure holds the code and the time of the last try that did not finish, and is null before one fails and once it is completed; XipSign tries again. The codes: credential_unconfigured, no signing key is set for the environment of the envelope; signer_unavailable, the signing key did not answer; signer_certificate_invalid, the signing certificate cannot be used; timestamp_missing, no timestamp was given; timestamp_invalid, a timestamp given did not verify; signature_invalid, the signature did not verify; signature_too_large, the signature did not fit in the file; document_altered, the sealed file did not begin with the file sealed; document_unreadable, the document is not a readable PDF; document_missing, the stored document is missing or is not the one recorded; storage_unavailable, the document store did not answer; ledger_unverified, the envelope's record did not verify; fields_mismatch, a field's value is not the one the record holds; final_document_invalid, the final document cannot be drawn. Once it is completed, sealed_copy holds the size, the SHA-256 and the time of its sealed copy, and is null before.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        System.Threading.Tasks.Task<Envelope> GetEnvelopeAsync(string id, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieve an envelope
        /// </summary>
        /// <remarks>
        /// Reads an envelope of the key's org and environment. Any other envelope answers not_found. An envelope every signer has signed and every approver has approved is signed until its seal is made, and completed after; with a signer or an approver still to act it is sent. A recipient's status can end handed_off, where a signer or an approver passed their turn to another person: handed_off_to names that person, who is a recipient of their own with the same order, so two recipients can share one order, and an envelope can hold more recipients than the request that made it named. While it is signed, seal_failure holds the code and the time of the last try that did not finish, and is null before one fails and once it is completed; XipSign tries again. The codes: credential_unconfigured, no signing key is set for the environment of the envelope; signer_unavailable, the signing key did not answer; signer_certificate_invalid, the signing certificate cannot be used; timestamp_missing, no timestamp was given; timestamp_invalid, a timestamp given did not verify; signature_invalid, the signature did not verify; signature_too_large, the signature did not fit in the file; document_altered, the sealed file did not begin with the file sealed; document_unreadable, the document is not a readable PDF; document_missing, the stored document is missing or is not the one recorded; storage_unavailable, the document store did not answer; ledger_unverified, the envelope's record did not verify; fields_mismatch, a field's value is not the one the record holds; final_document_invalid, the final document cannot be drawn. Once it is completed, sealed_copy holds the size, the SHA-256 and the time of its sealed copy, and is null before.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        System.Threading.Tasks.Task<ApiResponse<Envelope>> GetEnvelopeWithHttpInfoAsync(string id, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Retrieve an envelope's sealed copy
        /// </summary>
        /// <remarks>
        /// Answers a link to download the sealed copy of a completed envelope of the key's org and environment, with its size_bytes and sha256, which the downloaded file is checked against. The file is one PDF: the signed document, then the pages of any file a signer attached, then its certificate of completion as its last pages. The link is good until expires_at and stops at once if the key is revoked. An envelope that is not completed answers conflict, and any other answers not_found.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        System.Threading.Tasks.Task<SealedCopyDownload> GetSealedCopyAsync(string id, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieve an envelope's sealed copy
        /// </summary>
        /// <remarks>
        /// Answers a link to download the sealed copy of a completed envelope of the key's org and environment, with its size_bytes and sha256, which the downloaded file is checked against. The file is one PDF: the signed document, then the pages of any file a signer attached, then its certificate of completion as its last pages. The link is good until expires_at and stops at once if the key is revoked. An envelope that is not completed answers conflict, and any other answers not_found.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        System.Threading.Tasks.Task<ApiResponse<SealedCopyDownload>> GetSealedCopyWithHttpInfoAsync(string id, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Retrieve an envelope waiting on the person
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key, and answers only while the app holds a signing limit the person approved: without one, 403 signing_limit_required. The envelopes are those sent to the address the person proved when they approved the limit, from any sender, that are open and wait on the person's signature now. An envelope whose org asks for an emailed code is not among them. Reads one with its documents and the fields the person fills; any other envelope answers not_found. Its filled member holds what the sender and the signers who have signed already filled in on the documents, a signature or initials given as the signer's name and a hash, and an attached file by its name alone. The linked files do not show these, so show them to the person before they sign; the envelope's ledger records them as shown through the app. A field the sender tied to a checkbox of the person's with shown_when, whose field_id is the checkbox's field ID, shows only while that checkbox is checked where checked is true, or is not checked where checked is false: a field that does not show takes no entry. Each document has a link on the files host, and reading its bytes through the link is recorded in the envelope's ledger as a view made through the app, naming the app and the limit.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        System.Threading.Tasks.Task<SigningRequest> GetSigningRequestAsync(string id, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieve an envelope waiting on the person
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key, and answers only while the app holds a signing limit the person approved: without one, 403 signing_limit_required. The envelopes are those sent to the address the person proved when they approved the limit, from any sender, that are open and wait on the person's signature now. An envelope whose org asks for an emailed code is not among them. Reads one with its documents and the fields the person fills; any other envelope answers not_found. Its filled member holds what the sender and the signers who have signed already filled in on the documents, a signature or initials given as the signer's name and a hash, and an attached file by its name alone. The linked files do not show these, so show them to the person before they sign; the envelope's ledger records them as shown through the app. A field the sender tied to a checkbox of the person's with shown_when, whose field_id is the checkbox's field ID, shows only while that checkbox is checked where checked is true, or is not checked where checked is false: a field that does not show takes no entry. Each document has a link on the files host, and reading its bytes through the link is recorded in the envelope's ledger as a view made through the app, naming the app and the limit.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        System.Threading.Tasks.Task<ApiResponse<SigningRequest>> GetSigningRequestWithHttpInfoAsync(string id, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List envelopes
        /// </summary>
        /// <remarks>
        /// Lists the envelopes of the key's org and environment. Newest first, 20 a page where limit is not sent. starting_after takes a page's next_cursor and ending_before its previous_cursor, with the same state and search.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        System.Threading.Tasks.Task<EnvelopePage> ListEnvelopesAsync(string state = default, string startingAfter = default, string endingBefore = default, int? limit = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// List envelopes
        /// </summary>
        /// <remarks>
        /// Lists the envelopes of the key's org and environment. Newest first, 20 a page where limit is not sent. starting_after takes a page's next_cursor and ending_before its previous_cursor, with the same state and search.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        System.Threading.Tasks.Task<ApiResponse<EnvelopePage>> ListEnvelopesWithHttpInfoAsync(string state = default, string startingAfter = default, string endingBefore = default, int? limit = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List the envelopes waiting on the person
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key, and answers only while the app holds a signing limit the person approved: without one, 403 signing_limit_required. The envelopes are those sent to the address the person proved when they approved the limit, from any sender, that are open and wait on the person's signature now. An envelope whose org asks for an emailed code is not among them.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        System.Threading.Tasks.Task<SigningRequestPage> ListSigningRequestsAsync(string startingAfter = default, string endingBefore = default, int? limit = default, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// List the envelopes waiting on the person
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key, and answers only while the app holds a signing limit the person approved: without one, 403 signing_limit_required. The envelopes are those sent to the address the person proved when they approved the limit, from any sender, that are open and wait on the person's signature now. An envelope whose org asks for an emailed code is not among them.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        System.Threading.Tasks.Task<ApiResponse<SigningRequestPage>> ListSigningRequestsWithHttpInfoAsync(string startingAfter = default, string endingBefore = default, int? limit = default, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Search envelopes
        /// </summary>
        /// <remarks>
        /// Finds the envelopes of the key's org and environment whose title, or a recipient's name or email address, holds q, in any case. Newest first, 20 a page where limit is not sent. starting_after takes a page's next_cursor and ending_before its previous_cursor, with the same state and search.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        System.Threading.Tasks.Task<EnvelopePage> SearchEnvelopesAsync(SearchEnvelopes searchEnvelopes, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Search envelopes
        /// </summary>
        /// <remarks>
        /// Finds the envelopes of the key's org and environment whose title, or a recipient's name or email address, holds q, in any case. Newest first, 20 a page where limit is not sent. starting_after takes a page's next_cursor and ending_before its previous_cursor, with the same state and search.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        System.Threading.Tasks.Task<ApiResponse<EnvelopePage>> SearchEnvelopesWithHttpInfoAsync(SearchEnvelopes searchEnvelopes, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Sign the envelope as the person
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key, and answers only while the app holds a signing limit the person approved: without one, 403 signing_limit_required. The envelopes are those sent to the address the person proved when they approved the limit, from any sender, that are open and wait on the person's signature now. An envelope whose org asks for an emailed code is not among them. Signs the person's turn on one: XipSign types the name the sender gave the recipient as the signature, and as the initials where the envelope has an initials field, so no mark is sent. Exactly one of instruction and reference is required: the text of what the person told the app, or the app's own reference to it, which the record keeps with the app and the limit. An envelope that is not the person's to sign now answers not_found, a name the typed signature cannot draw answers mark_invalid, a field the person must fill and the request leaves empty answers field_value_required, and an entry that does not fit its field answers field_entry_invalid, each recording nothing. A field the sender tied to a checkbox of the person's with shown_when, whose field_id is the checkbox's field ID, shows only while that checkbox is checked where checked is true, or is not checked where checked is false: a field that does not show needs no value, and an entry for one answers field_entry_invalid. A field of kind attachment takes its file on XipSign's page alone, so a turn where one shows is signed there: the request answers field_value_required, recording nothing. A request sent again within 24 hours with the same Idempotency-Key is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        System.Threading.Tasks.Task<Signed> SignSigningRequestAsync(string id, string idempotencyKey, SignSigningRequest signSigningRequest, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Sign the envelope as the person
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key, and answers only while the app holds a signing limit the person approved: without one, 403 signing_limit_required. The envelopes are those sent to the address the person proved when they approved the limit, from any sender, that are open and wait on the person's signature now. An envelope whose org asks for an emailed code is not among them. Signs the person's turn on one: XipSign types the name the sender gave the recipient as the signature, and as the initials where the envelope has an initials field, so no mark is sent. Exactly one of instruction and reference is required: the text of what the person told the app, or the app's own reference to it, which the record keeps with the app and the limit. An envelope that is not the person's to sign now answers not_found, a name the typed signature cannot draw answers mark_invalid, a field the person must fill and the request leaves empty answers field_value_required, and an entry that does not fit its field answers field_entry_invalid, each recording nothing. A field the sender tied to a checkbox of the person's with shown_when, whose field_id is the checkbox's field ID, shows only while that checkbox is checked where checked is true, or is not checked where checked is false: a field that does not show needs no value, and an entry for one answers field_entry_invalid. A field of kind attachment takes its file on XipSign's page alone, so a turn where one shows is signed there: the request answers field_value_required, recording nothing. A request sent again within 24 hours with the same Idempotency-Key is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        System.Threading.Tasks.Task<ApiResponse<Signed>> SignSigningRequestWithHttpInfoAsync(string id, string idempotencyKey, SignSigningRequest signSigningRequest, System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Void an envelope
        /// </summary>
        /// <remarks>
        /// A request sent again within 24 hours with the same Idempotency-Key is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        System.Threading.Tasks.Task<EnvelopeVoided> VoidEnvelopeAsync(string id, string idempotencyKey, System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Void an envelope
        /// </summary>
        /// <remarks>
        /// A request sent again within 24 hours with the same Idempotency-Key is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        System.Threading.Tasks.Task<ApiResponse<EnvelopeVoided>> VoidEnvelopeWithHttpInfoAsync(string id, string idempotencyKey, System.Threading.CancellationToken cancellationToken = default);
        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IXipSignApi : IXipSignApiSync, IXipSignApiAsync
    {

    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class XipSignApi : IDisposable, IXipSignApi
    {
        private XipHub.XipSign.Sdk.Client.ExceptionFactory _exceptionFactory = (name, response) => null;

        public XipSignApi() : this((string)null)
        {
        }

        /// <param name="basePath">The target service's base path in URL format.</param>
        public XipSignApi(string basePath)
        {
            this.Configuration = XipHub.XipSign.Sdk.Client.Configuration.MergeConfigurations(
                XipHub.XipSign.Sdk.Client.GlobalConfiguration.Instance,
                new XipHub.XipSign.Sdk.Client.Configuration { BasePath = basePath }
            );
            this.ApiClient = new XipHub.XipSign.Sdk.Client.ApiClient(this.Configuration.BasePath);
            this.Client =  this.ApiClient;
            this.AsynchronousClient = this.ApiClient;
            this.ExceptionFactory = XipHub.XipSign.Sdk.Client.Configuration.DefaultExceptionFactory;
        }

        public XipSignApi(XipHub.XipSign.Sdk.Client.Configuration configuration)
        {
            if (configuration == null) throw new ArgumentNullException("configuration");

            this.Configuration = XipHub.XipSign.Sdk.Client.Configuration.MergeConfigurations(
                XipHub.XipSign.Sdk.Client.GlobalConfiguration.Instance,
                configuration
            );
            this.ApiClient = new XipHub.XipSign.Sdk.Client.ApiClient(this.Configuration.BasePath);
            this.Client = this.ApiClient;
            this.AsynchronousClient = this.ApiClient;
            ExceptionFactory = XipHub.XipSign.Sdk.Client.Configuration.DefaultExceptionFactory;
        }

        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        public XipSignApi(HttpClient client, HttpClientHandler handler = null) : this(client, (string)null, handler)
        {
        }

        /// <param name="basePath">The target service's base path in URL format.</param>
        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        public XipSignApi(HttpClient client, string basePath, HttpClientHandler handler = null)
        {
            if (client == null) throw new ArgumentNullException("client");

            this.Configuration = XipHub.XipSign.Sdk.Client.Configuration.MergeConfigurations(
                XipHub.XipSign.Sdk.Client.GlobalConfiguration.Instance,
                new XipHub.XipSign.Sdk.Client.Configuration { BasePath = basePath }
            );
            this.ApiClient = new XipHub.XipSign.Sdk.Client.ApiClient(client, this.Configuration.BasePath, handler);
            this.Client =  this.ApiClient;
            this.AsynchronousClient = this.ApiClient;
            this.ExceptionFactory = XipHub.XipSign.Sdk.Client.Configuration.DefaultExceptionFactory;
        }

        /// <param name="handler">An optional instance of HttpClientHandler that is used by HttpClient.</param>
        public XipSignApi(HttpClient client, XipHub.XipSign.Sdk.Client.Configuration configuration, HttpClientHandler handler = null)
        {
            if (configuration == null) throw new ArgumentNullException("configuration");
            if (client == null) throw new ArgumentNullException("client");

            this.Configuration = XipHub.XipSign.Sdk.Client.Configuration.MergeConfigurations(
                XipHub.XipSign.Sdk.Client.GlobalConfiguration.Instance,
                configuration
            );
            this.ApiClient = new XipHub.XipSign.Sdk.Client.ApiClient(client, this.Configuration.BasePath, handler);
            this.Client = this.ApiClient;
            this.AsynchronousClient = this.ApiClient;
            ExceptionFactory = XipHub.XipSign.Sdk.Client.Configuration.DefaultExceptionFactory;
        }

        /// <param name="client">The client interface for synchronous API access.</param>
        /// <param name="asyncClient">The client interface for asynchronous API access.</param>
        public XipSignApi(XipHub.XipSign.Sdk.Client.ISynchronousClient client, XipHub.XipSign.Sdk.Client.IAsynchronousClient asyncClient, XipHub.XipSign.Sdk.Client.IReadableConfiguration configuration)
        {
            if (client == null) throw new ArgumentNullException("client");
            if (asyncClient == null) throw new ArgumentNullException("asyncClient");
            if (configuration == null) throw new ArgumentNullException("configuration");

            this.Client = client;
            this.AsynchronousClient = asyncClient;
            this.Configuration = configuration;
            this.ExceptionFactory = XipHub.XipSign.Sdk.Client.Configuration.DefaultExceptionFactory;
        }

        /// <summary>
        /// Disposes resources if they were created by us
        /// </summary>
        public void Dispose()
        {
            this.ApiClient?.Dispose();
        }

        /// <summary>
        /// Holds the ApiClient if created
        /// </summary>
        public XipHub.XipSign.Sdk.Client.ApiClient ApiClient { get; set; } = null;

        /// <summary>
        /// The client for accessing this underlying API asynchronously.
        /// </summary>
        public XipHub.XipSign.Sdk.Client.IAsynchronousClient AsynchronousClient { get; set; }

        /// <summary>
        /// The client for accessing this underlying API synchronously.
        /// </summary>
        public XipHub.XipSign.Sdk.Client.ISynchronousClient Client { get; set; }

        /// <summary>
        /// Gets the base path of the API client.
        /// </summary>
        /// <value>The base path</value>
        public string GetBasePath()
        {
            return this.Configuration.BasePath;
        }

        public XipHub.XipSign.Sdk.Client.IReadableConfiguration Configuration { get; set; }

        /// <summary>
        /// Provides a factory method hook for the creation of exceptions.
        /// </summary>
        public XipHub.XipSign.Sdk.Client.ExceptionFactory ExceptionFactory
        {
            get
            {
                if (_exceptionFactory != null && _exceptionFactory.GetInvocationList().Length > 1)
                {
                    throw new InvalidOperationException("Multicast delegate for ExceptionFactory is unsupported.");
                }
                return _exceptionFactory;
            }
            set { _exceptionFactory = value; }
        }

        /// <summary>
        /// Convert a document to a PDF
        /// </summary>
        /// <remarks>
        /// Turns a file into a PDF and answers it as an envelope's document, to send as documents[0] of the create request. The name's extension says the format, one of .doc .docx .docm .dot .dotx .dotm .rtf .txt .htm .html .wpd .xls .xlsx .xlsm .csv .ppt .pptx .pptm .pps .ppsx .pot .potx .jpg .jpeg .png .gif .bmp .tif .tiff, and the bytes must be of that kind. The file and the PDF are each at most 25 MiB, which the request and the answer hold as base64. The answer's name is the file's with .pdf in place of its extension. A request sent again converts again. The envelope's document is XipSign's copy of this PDF: place the fields by position on its pages.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public ConvertedDocument ConvertDocument(ConvertDocument convertDocument)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<ConvertedDocument> localVarResponse = ConvertDocumentWithHttpInfo(convertDocument);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Convert a document to a PDF
        /// </summary>
        /// <remarks>
        /// Turns a file into a PDF and answers it as an envelope's document, to send as documents[0] of the create request. The name's extension says the format, one of .doc .docx .docm .dot .dotx .dotm .rtf .txt .htm .html .wpd .xls .xlsx .xlsm .csv .ppt .pptx .pptm .pps .ppsx .pot .potx .jpg .jpeg .png .gif .bmp .tif .tiff, and the bytes must be of that kind. The file and the PDF are each at most 25 MiB, which the request and the answer hold as base64. The answer's name is the file's with .pdf in place of its extension. A request sent again converts again. The envelope's document is XipSign's copy of this PDF: place the fields by position on its pages.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public XipHub.XipSign.Sdk.Client.ApiResponse<ConvertedDocument> ConvertDocumentWithHttpInfo(ConvertDocument convertDocument)
        {
            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = convertDocument;


            // make the HTTP request
            var localVarResponse = this.Client.Post<ConvertedDocument>("/document-conversions", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ConvertDocument", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Convert a document to a PDF
        /// </summary>
        /// <remarks>
        /// Turns a file into a PDF and answers it as an envelope's document, to send as documents[0] of the create request. The name's extension says the format, one of .doc .docx .docm .dot .dotx .dotm .rtf .txt .htm .html .wpd .xls .xlsx .xlsm .csv .ppt .pptx .pptm .pps .ppsx .pot .potx .jpg .jpeg .png .gif .bmp .tif .tiff, and the bytes must be of that kind. The file and the PDF are each at most 25 MiB, which the request and the answer hold as base64. The answer's name is the file's with .pdf in place of its extension. A request sent again converts again. The envelope's document is XipSign's copy of this PDF: place the fields by position on its pages.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public async System.Threading.Tasks.Task<ConvertedDocument> ConvertDocumentAsync(ConvertDocument convertDocument, System.Threading.CancellationToken cancellationToken = default)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<ConvertedDocument> localVarResponse = await ConvertDocumentWithHttpInfoAsync(convertDocument, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Convert a document to a PDF
        /// </summary>
        /// <remarks>
        /// Turns a file into a PDF and answers it as an envelope's document, to send as documents[0] of the create request. The name's extension says the format, one of .doc .docx .docm .dot .dotx .dotm .rtf .txt .htm .html .wpd .xls .xlsx .xlsm .csv .ppt .pptx .pptm .pps .ppsx .pot .potx .jpg .jpeg .png .gif .bmp .tif .tiff, and the bytes must be of that kind. The file and the PDF are each at most 25 MiB, which the request and the answer hold as base64. The answer's name is the file's with .pdf in place of its extension. A request sent again converts again. The envelope's document is XipSign's copy of this PDF: place the fields by position on its pages.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public async System.Threading.Tasks.Task<XipHub.XipSign.Sdk.Client.ApiResponse<ConvertedDocument>> ConvertDocumentWithHttpInfoAsync(ConvertDocument convertDocument, System.Threading.CancellationToken cancellationToken = default)
        {

            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = convertDocument;


            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<ConvertedDocument>("/document-conversions", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ConvertDocument", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a draft
        /// </summary>
        /// <remarks>
        /// Reads each document from its url once and keeps it: an https link on a public host, answering 200 with a PDF of at most 25 MiB whose SHA-256 is sha256. XipSign keeps its own copy of the document, which the signer is shown and which is sealed: the envelope's documents give that copy's size_bytes and sha256. A document is at most 2000 pages. One XipSign does not take answers invalid_request, whose details give its place as document and a reason: unreadable, signed, too_many_pages. Send the person to prepare_url, which opens the draft in the web app for sender_email, signed in and a member of the key's org: the first time before expires_at, and for that person alone after. The envelope they send has the draft's id and the key's mode, so getEnvelope and getSealedCopy read it and the org's webhooks of that mode are told of it. An org's drafts are limited: past the limit the answer is rate_limit_exceeded, with Retry-After. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id, prepare_url null.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        public DraftCreated CreateDraft(string idempotencyKey, CreateDraft createDraft)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<DraftCreated> localVarResponse = CreateDraftWithHttpInfo(idempotencyKey, createDraft);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a draft
        /// </summary>
        /// <remarks>
        /// Reads each document from its url once and keeps it: an https link on a public host, answering 200 with a PDF of at most 25 MiB whose SHA-256 is sha256. XipSign keeps its own copy of the document, which the signer is shown and which is sealed: the envelope's documents give that copy's size_bytes and sha256. A document is at most 2000 pages. One XipSign does not take answers invalid_request, whose details give its place as document and a reason: unreadable, signed, too_many_pages. Send the person to prepare_url, which opens the draft in the web app for sender_email, signed in and a member of the key's org: the first time before expires_at, and for that person alone after. The envelope they send has the draft's id and the key's mode, so getEnvelope and getSealedCopy read it and the org's webhooks of that mode are told of it. An org's drafts are limited: past the limit the answer is rate_limit_exceeded, with Retry-After. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id, prepare_url null.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        public XipHub.XipSign.Sdk.Client.ApiResponse<DraftCreated> CreateDraftWithHttpInfo(string idempotencyKey, CreateDraft createDraft)
        {
            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.HeaderParameters.Add("Idempotency-Key", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(idempotencyKey)); // header parameter
            localVarRequestOptions.Data = createDraft;


            // make the HTTP request
            var localVarResponse = this.Client.Post<DraftCreated>("/drafts", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateDraft", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a draft
        /// </summary>
        /// <remarks>
        /// Reads each document from its url once and keeps it: an https link on a public host, answering 200 with a PDF of at most 25 MiB whose SHA-256 is sha256. XipSign keeps its own copy of the document, which the signer is shown and which is sealed: the envelope's documents give that copy's size_bytes and sha256. A document is at most 2000 pages. One XipSign does not take answers invalid_request, whose details give its place as document and a reason: unreadable, signed, too_many_pages. Send the person to prepare_url, which opens the draft in the web app for sender_email, signed in and a member of the key's org: the first time before expires_at, and for that person alone after. The envelope they send has the draft's id and the key's mode, so getEnvelope and getSealedCopy read it and the org's webhooks of that mode are told of it. An org's drafts are limited: past the limit the answer is rate_limit_exceeded, with Retry-After. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id, prepare_url null.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        public async System.Threading.Tasks.Task<DraftCreated> CreateDraftAsync(string idempotencyKey, CreateDraft createDraft, System.Threading.CancellationToken cancellationToken = default)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<DraftCreated> localVarResponse = await CreateDraftWithHttpInfoAsync(idempotencyKey, createDraft, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a draft
        /// </summary>
        /// <remarks>
        /// Reads each document from its url once and keeps it: an https link on a public host, answering 200 with a PDF of at most 25 MiB whose SHA-256 is sha256. XipSign keeps its own copy of the document, which the signer is shown and which is sealed: the envelope's documents give that copy's size_bytes and sha256. A document is at most 2000 pages. One XipSign does not take answers invalid_request, whose details give its place as document and a reason: unreadable, signed, too_many_pages. Send the person to prepare_url, which opens the draft in the web app for sender_email, signed in and a member of the key's org: the first time before expires_at, and for that person alone after. The envelope they send has the draft's id and the key's mode, so getEnvelope and getSealedCopy read it and the org's webhooks of that mode are told of it. An org's drafts are limited: past the limit the answer is rate_limit_exceeded, with Retry-After. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id, prepare_url null.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        public async System.Threading.Tasks.Task<XipHub.XipSign.Sdk.Client.ApiResponse<DraftCreated>> CreateDraftWithHttpInfoAsync(string idempotencyKey, CreateDraft createDraft, System.Threading.CancellationToken cancellationToken = default)
        {

            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.HeaderParameters.Add("Idempotency-Key", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(idempotencyKey)); // header parameter
            localVarRequestOptions.Data = createDraft;


            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<DraftCreated>("/drafts", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateDraft", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create an envelope
        /// </summary>
        /// <remarks>
        /// The document is at most 25 MiB, which the request holds as base64. XipSign keeps its own copy of the document, which the signer is shown and which is sealed: the envelope's documents give that copy's size_bytes and sha256. A document is at most 2000 pages. One XipSign does not take answers invalid_request, whose details give its place as document and a reason: unreadable, signed, too_many_pages. A field with shown_when shows only while the checkbox it names, by its place in fields from 1, is checked where checked is true, or is not checked where checked is false: the checkbox is another field of the same recipient and has no shown_when of its own. A field that is not showing needs no value and is not in the sealed copy. A value given to a field that the sender's own checkbox keeps from ever showing answers invalid_request. A field of kind attachment asks its signer for one file, a PDF, JPG or PNG of at most 100 pages, in the words of its label where it has one, and an envelope holds at most 5 of them. The pages of each attached file follow the documents' in the sealed copy, before its certificate of completion. An org's envelopes are limited, and so are those to one address, counted for each recipient whose mail reaches it, the recipient's own and the host's of a signer in person: past a limit the answer is rate_limit_exceeded, with Retry-After. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        public EnvelopeCreated CreateEnvelope(string idempotencyKey, CreateEnvelope createEnvelope)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<EnvelopeCreated> localVarResponse = CreateEnvelopeWithHttpInfo(idempotencyKey, createEnvelope);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create an envelope
        /// </summary>
        /// <remarks>
        /// The document is at most 25 MiB, which the request holds as base64. XipSign keeps its own copy of the document, which the signer is shown and which is sealed: the envelope's documents give that copy's size_bytes and sha256. A document is at most 2000 pages. One XipSign does not take answers invalid_request, whose details give its place as document and a reason: unreadable, signed, too_many_pages. A field with shown_when shows only while the checkbox it names, by its place in fields from 1, is checked where checked is true, or is not checked where checked is false: the checkbox is another field of the same recipient and has no shown_when of its own. A field that is not showing needs no value and is not in the sealed copy. A value given to a field that the sender's own checkbox keeps from ever showing answers invalid_request. A field of kind attachment asks its signer for one file, a PDF, JPG or PNG of at most 100 pages, in the words of its label where it has one, and an envelope holds at most 5 of them. The pages of each attached file follow the documents' in the sealed copy, before its certificate of completion. An org's envelopes are limited, and so are those to one address, counted for each recipient whose mail reaches it, the recipient's own and the host's of a signer in person: past a limit the answer is rate_limit_exceeded, with Retry-After. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        public XipHub.XipSign.Sdk.Client.ApiResponse<EnvelopeCreated> CreateEnvelopeWithHttpInfo(string idempotencyKey, CreateEnvelope createEnvelope)
        {
            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.HeaderParameters.Add("Idempotency-Key", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(idempotencyKey)); // header parameter
            localVarRequestOptions.Data = createEnvelope;


            // make the HTTP request
            var localVarResponse = this.Client.Post<EnvelopeCreated>("/envelopes", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateEnvelope", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create an envelope
        /// </summary>
        /// <remarks>
        /// The document is at most 25 MiB, which the request holds as base64. XipSign keeps its own copy of the document, which the signer is shown and which is sealed: the envelope's documents give that copy's size_bytes and sha256. A document is at most 2000 pages. One XipSign does not take answers invalid_request, whose details give its place as document and a reason: unreadable, signed, too_many_pages. A field with shown_when shows only while the checkbox it names, by its place in fields from 1, is checked where checked is true, or is not checked where checked is false: the checkbox is another field of the same recipient and has no shown_when of its own. A field that is not showing needs no value and is not in the sealed copy. A value given to a field that the sender's own checkbox keeps from ever showing answers invalid_request. A field of kind attachment asks its signer for one file, a PDF, JPG or PNG of at most 100 pages, in the words of its label where it has one, and an envelope holds at most 5 of them. The pages of each attached file follow the documents' in the sealed copy, before its certificate of completion. An org's envelopes are limited, and so are those to one address, counted for each recipient whose mail reaches it, the recipient's own and the host's of a signer in person: past a limit the answer is rate_limit_exceeded, with Retry-After. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        public async System.Threading.Tasks.Task<EnvelopeCreated> CreateEnvelopeAsync(string idempotencyKey, CreateEnvelope createEnvelope, System.Threading.CancellationToken cancellationToken = default)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<EnvelopeCreated> localVarResponse = await CreateEnvelopeWithHttpInfoAsync(idempotencyKey, createEnvelope, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create an envelope
        /// </summary>
        /// <remarks>
        /// The document is at most 25 MiB, which the request holds as base64. XipSign keeps its own copy of the document, which the signer is shown and which is sealed: the envelope's documents give that copy's size_bytes and sha256. A document is at most 2000 pages. One XipSign does not take answers invalid_request, whose details give its place as document and a reason: unreadable, signed, too_many_pages. A field with shown_when shows only while the checkbox it names, by its place in fields from 1, is checked where checked is true, or is not checked where checked is false: the checkbox is another field of the same recipient and has no shown_when of its own. A field that is not showing needs no value and is not in the sealed copy. A value given to a field that the sender's own checkbox keeps from ever showing answers invalid_request. A field of kind attachment asks its signer for one file, a PDF, JPG or PNG of at most 100 pages, in the words of its label where it has one, and an envelope holds at most 5 of them. The pages of each attached file follow the documents' in the sealed copy, before its certificate of completion. An org's envelopes are limited, and so are those to one address, counted for each recipient whose mail reaches it, the recipient's own and the host's of a signer in person: past a limit the answer is rate_limit_exceeded, with Retry-After. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        public async System.Threading.Tasks.Task<XipHub.XipSign.Sdk.Client.ApiResponse<EnvelopeCreated>> CreateEnvelopeWithHttpInfoAsync(string idempotencyKey, CreateEnvelope createEnvelope, System.Threading.CancellationToken cancellationToken = default)
        {

            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.HeaderParameters.Add("Idempotency-Key", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(idempotencyKey)); // header parameter
            localVarRequestOptions.Data = createEnvelope;


            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<EnvelopeCreated>("/envelopes", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateEnvelope", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create an envelope from a template
        /// </summary>
        /// <remarks>
        /// Creates an envelope from a template of the key's org, with the template's document, fields and signing order. recipients holds one person for each of the template's roles, in the template's order, and each signs, approves or gets a copy as the role in their place does. A role that signs in person takes its host's address in host_email, and no other role takes one. Any other template answers not_found. An org's envelopes are limited, and so are those to one recipient's address: past a limit the answer is rate_limit_exceeded, with Retry-After. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        public EnvelopeCreated CreateEnvelopeFromTemplate(string id, string idempotencyKey, CreateEnvelopeFromTemplate createEnvelopeFromTemplate)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<EnvelopeCreated> localVarResponse = CreateEnvelopeFromTemplateWithHttpInfo(id, idempotencyKey, createEnvelopeFromTemplate);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create an envelope from a template
        /// </summary>
        /// <remarks>
        /// Creates an envelope from a template of the key's org, with the template's document, fields and signing order. recipients holds one person for each of the template's roles, in the template's order, and each signs, approves or gets a copy as the role in their place does. A role that signs in person takes its host's address in host_email, and no other role takes one. Any other template answers not_found. An org's envelopes are limited, and so are those to one recipient's address: past a limit the answer is rate_limit_exceeded, with Retry-After. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        public XipHub.XipSign.Sdk.Client.ApiResponse<EnvelopeCreated> CreateEnvelopeFromTemplateWithHttpInfo(string id, string idempotencyKey, CreateEnvelopeFromTemplate createEnvelopeFromTemplate)
        {
            // An id whose segment is empty, "." or ".." would ask another route: System.Uri removes a dot segment.
            XipHub.XipSign.Sdk.PathSegments.Check(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id), "CreateEnvelopeFromTemplate");

            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("id", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.HeaderParameters.Add("Idempotency-Key", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(idempotencyKey)); // header parameter
            localVarRequestOptions.Data = createEnvelopeFromTemplate;


            // make the HTTP request
            var localVarResponse = this.Client.Post<EnvelopeCreated>("/templates/{id}/envelopes", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateEnvelopeFromTemplate", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create an envelope from a template
        /// </summary>
        /// <remarks>
        /// Creates an envelope from a template of the key's org, with the template's document, fields and signing order. recipients holds one person for each of the template's roles, in the template's order, and each signs, approves or gets a copy as the role in their place does. A role that signs in person takes its host's address in host_email, and no other role takes one. Any other template answers not_found. An org's envelopes are limited, and so are those to one recipient's address: past a limit the answer is rate_limit_exceeded, with Retry-After. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        public async System.Threading.Tasks.Task<EnvelopeCreated> CreateEnvelopeFromTemplateAsync(string id, string idempotencyKey, CreateEnvelopeFromTemplate createEnvelopeFromTemplate, System.Threading.CancellationToken cancellationToken = default)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<EnvelopeCreated> localVarResponse = await CreateEnvelopeFromTemplateWithHttpInfoAsync(id, idempotencyKey, createEnvelopeFromTemplate, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create an envelope from a template
        /// </summary>
        /// <remarks>
        /// Creates an envelope from a template of the key's org, with the template's document, fields and signing order. recipients holds one person for each of the template's roles, in the template's order, and each signs, approves or gets a copy as the role in their place does. A role that signs in person takes its host's address in host_email, and no other role takes one. Any other template answers not_found. An org's envelopes are limited, and so are those to one recipient's address: past a limit the answer is rate_limit_exceeded, with Retry-After. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        public async System.Threading.Tasks.Task<XipHub.XipSign.Sdk.Client.ApiResponse<EnvelopeCreated>> CreateEnvelopeFromTemplateWithHttpInfoAsync(string id, string idempotencyKey, CreateEnvelopeFromTemplate createEnvelopeFromTemplate, System.Threading.CancellationToken cancellationToken = default)
        {
            // An id whose segment is empty, "." or ".." would ask another route: System.Uri removes a dot segment.
            XipHub.XipSign.Sdk.PathSegments.Check(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id), "CreateEnvelopeFromTemplate");


            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("id", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.HeaderParameters.Add("Idempotency-Key", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(idempotencyKey)); // header parameter
            localVarRequestOptions.Data = createEnvelopeFromTemplate;


            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<EnvelopeCreated>("/templates/{id}/envelopes", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateEnvelopeFromTemplate", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a signing session
        /// </summary>
        /// <remarks>
        /// Makes a session for a signer whose turn has come, in an envelope that is open, and answers with the embed_url to frame at origin: it opens once, until expires_at. A signer who signs in person, whose recipient names a host_email, has no signing session: the host's link opens their page, and the request answers invalid_request. At most 50 sessions are made for a signer in an envelope; past that, 409 conflict. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id, embed_url null. At each end it shows, the frame posts {\"type\":\"xipsign.signing.ended\",\"session_id\",\"envelope_id\",\"outcome\"} to window.parent, targeted at origin, with outcome one of signed, approved, declined, handed_off, expired, closed, not_your_turn, code_locked, gone, envelope_id null on gone. Check the message's origin and its source frame, and take the signed webhook as the outcome: the message carries no proof.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        public SigningSession CreateSigningSession(string id, string idempotencyKey, CreateSigningSession createSigningSession)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<SigningSession> localVarResponse = CreateSigningSessionWithHttpInfo(id, idempotencyKey, createSigningSession);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a signing session
        /// </summary>
        /// <remarks>
        /// Makes a session for a signer whose turn has come, in an envelope that is open, and answers with the embed_url to frame at origin: it opens once, until expires_at. A signer who signs in person, whose recipient names a host_email, has no signing session: the host's link opens their page, and the request answers invalid_request. At most 50 sessions are made for a signer in an envelope; past that, 409 conflict. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id, embed_url null. At each end it shows, the frame posts {\"type\":\"xipsign.signing.ended\",\"session_id\",\"envelope_id\",\"outcome\"} to window.parent, targeted at origin, with outcome one of signed, approved, declined, handed_off, expired, closed, not_your_turn, code_locked, gone, envelope_id null on gone. Check the message's origin and its source frame, and take the signed webhook as the outcome: the message carries no proof.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        public XipHub.XipSign.Sdk.Client.ApiResponse<SigningSession> CreateSigningSessionWithHttpInfo(string id, string idempotencyKey, CreateSigningSession createSigningSession)
        {
            // An id whose segment is empty, "." or ".." would ask another route: System.Uri removes a dot segment.
            XipHub.XipSign.Sdk.PathSegments.Check(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id), "CreateSigningSession");

            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("id", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.HeaderParameters.Add("Idempotency-Key", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(idempotencyKey)); // header parameter
            localVarRequestOptions.Data = createSigningSession;


            // make the HTTP request
            var localVarResponse = this.Client.Post<SigningSession>("/envelopes/{id}/signing-sessions", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateSigningSession", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Create a signing session
        /// </summary>
        /// <remarks>
        /// Makes a session for a signer whose turn has come, in an envelope that is open, and answers with the embed_url to frame at origin: it opens once, until expires_at. A signer who signs in person, whose recipient names a host_email, has no signing session: the host's link opens their page, and the request answers invalid_request. At most 50 sessions are made for a signer in an envelope; past that, 409 conflict. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id, embed_url null. At each end it shows, the frame posts {\"type\":\"xipsign.signing.ended\",\"session_id\",\"envelope_id\",\"outcome\"} to window.parent, targeted at origin, with outcome one of signed, approved, declined, handed_off, expired, closed, not_your_turn, code_locked, gone, envelope_id null on gone. Check the message's origin and its source frame, and take the signed webhook as the outcome: the message carries no proof.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        public async System.Threading.Tasks.Task<SigningSession> CreateSigningSessionAsync(string id, string idempotencyKey, CreateSigningSession createSigningSession, System.Threading.CancellationToken cancellationToken = default)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<SigningSession> localVarResponse = await CreateSigningSessionWithHttpInfoAsync(id, idempotencyKey, createSigningSession, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Create a signing session
        /// </summary>
        /// <remarks>
        /// Makes a session for a signer whose turn has come, in an envelope that is open, and answers with the embed_url to frame at origin: it opens once, until expires_at. A signer who signs in person, whose recipient names a host_email, has no signing session: the host's link opens their page, and the request answers invalid_request. At most 50 sessions are made for a signer in an envelope; past that, 409 conflict. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id, embed_url null. At each end it shows, the frame posts {\"type\":\"xipsign.signing.ended\",\"session_id\",\"envelope_id\",\"outcome\"} to window.parent, targeted at origin, with outcome one of signed, approved, declined, handed_off, expired, closed, not_your_turn, code_locked, gone, envelope_id null on gone. Check the message's origin and its source frame, and take the signed webhook as the outcome: the message carries no proof.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        public async System.Threading.Tasks.Task<XipHub.XipSign.Sdk.Client.ApiResponse<SigningSession>> CreateSigningSessionWithHttpInfoAsync(string id, string idempotencyKey, CreateSigningSession createSigningSession, System.Threading.CancellationToken cancellationToken = default)
        {
            // An id whose segment is empty, "." or ".." would ask another route: System.Uri removes a dot segment.
            XipHub.XipSign.Sdk.PathSegments.Check(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id), "CreateSigningSession");


            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("id", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.HeaderParameters.Add("Idempotency-Key", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(idempotencyKey)); // header parameter
            localVarRequestOptions.Data = createSigningSession;


            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<SigningSession>("/envelopes/{id}/signing-sessions", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateSigningSession", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Add a webhook
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key. The webhook is sent the events it names, of the live envelopes of the organization the app was connected in. A person's app holds at most 50 webhooks; past that, 409 conflict. A webhook is removed when the app is disconnected or the person leaves the organization, and when its address answers 410. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id, secret null.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        public WebhookCreated CreateWebhook(string idempotencyKey, CreateWebhook createWebhook)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<WebhookCreated> localVarResponse = CreateWebhookWithHttpInfo(idempotencyKey, createWebhook);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Add a webhook
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key. The webhook is sent the events it names, of the live envelopes of the organization the app was connected in. A person's app holds at most 50 webhooks; past that, 409 conflict. A webhook is removed when the app is disconnected or the person leaves the organization, and when its address answers 410. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id, secret null.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        public XipHub.XipSign.Sdk.Client.ApiResponse<WebhookCreated> CreateWebhookWithHttpInfo(string idempotencyKey, CreateWebhook createWebhook)
        {
            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.HeaderParameters.Add("Idempotency-Key", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(idempotencyKey)); // header parameter
            localVarRequestOptions.Data = createWebhook;


            // make the HTTP request
            var localVarResponse = this.Client.Post<WebhookCreated>("/webhooks", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateWebhook", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Add a webhook
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key. The webhook is sent the events it names, of the live envelopes of the organization the app was connected in. A person's app holds at most 50 webhooks; past that, 409 conflict. A webhook is removed when the app is disconnected or the person leaves the organization, and when its address answers 410. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id, secret null.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        public async System.Threading.Tasks.Task<WebhookCreated> CreateWebhookAsync(string idempotencyKey, CreateWebhook createWebhook, System.Threading.CancellationToken cancellationToken = default)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<WebhookCreated> localVarResponse = await CreateWebhookWithHttpInfoAsync(idempotencyKey, createWebhook, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Add a webhook
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key. The webhook is sent the events it names, of the live envelopes of the organization the app was connected in. A person's app holds at most 50 webhooks; past that, 409 conflict. A webhook is removed when the app is disconnected or the person leaves the organization, and when its address answers 410. A request sent again within 24 hours with the same Idempotency-Key and body is answered with the first response and its X-Request-Id, secret null.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        public async System.Threading.Tasks.Task<XipHub.XipSign.Sdk.Client.ApiResponse<WebhookCreated>> CreateWebhookWithHttpInfoAsync(string idempotencyKey, CreateWebhook createWebhook, System.Threading.CancellationToken cancellationToken = default)
        {

            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.HeaderParameters.Add("Idempotency-Key", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(idempotencyKey)); // header parameter
            localVarRequestOptions.Data = createWebhook;


            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<WebhookCreated>("/webhooks", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CreateWebhook", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Remove a webhook
        /// </summary>
        /// <remarks>
        /// Takes the access token of the app that added the webhook.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public void DeleteWebhook(string id)
        {
            DeleteWebhookWithHttpInfo(id);
        }

        /// <summary>
        /// Remove a webhook
        /// </summary>
        /// <remarks>
        /// Takes the access token of the app that added the webhook.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <returns>ApiResponse of Object(void)</returns>
        public XipHub.XipSign.Sdk.Client.ApiResponse<Object> DeleteWebhookWithHttpInfo(string id)
        {
            // An id whose segment is empty, "." or ".." would ask another route: System.Uri removes a dot segment.
            XipHub.XipSign.Sdk.PathSegments.Check(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id), "DeleteWebhook");

            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("id", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id)); // path parameter


            // make the HTTP request
            var localVarResponse = this.Client.Delete<Object>("/webhooks/{id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteWebhook", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Remove a webhook
        /// </summary>
        /// <remarks>
        /// Takes the access token of the app that added the webhook.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public async System.Threading.Tasks.Task DeleteWebhookAsync(string id, System.Threading.CancellationToken cancellationToken = default)
        {
            await DeleteWebhookWithHttpInfoAsync(id, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Remove a webhook
        /// </summary>
        /// <remarks>
        /// Takes the access token of the app that added the webhook.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public async System.Threading.Tasks.Task<XipHub.XipSign.Sdk.Client.ApiResponse<Object>> DeleteWebhookWithHttpInfoAsync(string id, System.Threading.CancellationToken cancellationToken = default)
        {
            // An id whose segment is empty, "." or ".." would ask another route: System.Uri removes a dot segment.
            XipHub.XipSign.Sdk.PathSegments.Check(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id), "DeleteWebhook");


            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("id", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id)); // path parameter


            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.DeleteAsync<Object>("/webhooks/{id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("DeleteWebhook", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Retrieve the connection
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public Connection GetConnection()
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<Connection> localVarResponse = GetConnectionWithHttpInfo();
            return localVarResponse.Data;
        }

        /// <summary>
        /// Retrieve the connection
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public XipHub.XipSign.Sdk.Client.ApiResponse<Connection> GetConnectionWithHttpInfo()
        {
            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);



            // make the HTTP request
            var localVarResponse = this.Client.Get<Connection>("/connection", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetConnection", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Retrieve the connection
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public async System.Threading.Tasks.Task<Connection> GetConnectionAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<Connection> localVarResponse = await GetConnectionWithHttpInfoAsync(cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Retrieve the connection
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public async System.Threading.Tasks.Task<XipHub.XipSign.Sdk.Client.ApiResponse<Connection>> GetConnectionWithHttpInfoAsync(System.Threading.CancellationToken cancellationToken = default)
        {

            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);



            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<Connection>("/connection", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetConnection", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Retrieve an envelope
        /// </summary>
        /// <remarks>
        /// Reads an envelope of the key's org and environment. Any other envelope answers not_found. An envelope every signer has signed and every approver has approved is signed until its seal is made, and completed after; with a signer or an approver still to act it is sent. A recipient's status can end handed_off, where a signer or an approver passed their turn to another person: handed_off_to names that person, who is a recipient of their own with the same order, so two recipients can share one order, and an envelope can hold more recipients than the request that made it named. While it is signed, seal_failure holds the code and the time of the last try that did not finish, and is null before one fails and once it is completed; XipSign tries again. The codes: credential_unconfigured, no signing key is set for the environment of the envelope; signer_unavailable, the signing key did not answer; signer_certificate_invalid, the signing certificate cannot be used; timestamp_missing, no timestamp was given; timestamp_invalid, a timestamp given did not verify; signature_invalid, the signature did not verify; signature_too_large, the signature did not fit in the file; document_altered, the sealed file did not begin with the file sealed; document_unreadable, the document is not a readable PDF; document_missing, the stored document is missing or is not the one recorded; storage_unavailable, the document store did not answer; ledger_unverified, the envelope's record did not verify; fields_mismatch, a field's value is not the one the record holds; final_document_invalid, the final document cannot be drawn. Once it is completed, sealed_copy holds the size, the SHA-256 and the time of its sealed copy, and is null before.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public Envelope GetEnvelope(string id)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<Envelope> localVarResponse = GetEnvelopeWithHttpInfo(id);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Retrieve an envelope
        /// </summary>
        /// <remarks>
        /// Reads an envelope of the key's org and environment. Any other envelope answers not_found. An envelope every signer has signed and every approver has approved is signed until its seal is made, and completed after; with a signer or an approver still to act it is sent. A recipient's status can end handed_off, where a signer or an approver passed their turn to another person: handed_off_to names that person, who is a recipient of their own with the same order, so two recipients can share one order, and an envelope can hold more recipients than the request that made it named. While it is signed, seal_failure holds the code and the time of the last try that did not finish, and is null before one fails and once it is completed; XipSign tries again. The codes: credential_unconfigured, no signing key is set for the environment of the envelope; signer_unavailable, the signing key did not answer; signer_certificate_invalid, the signing certificate cannot be used; timestamp_missing, no timestamp was given; timestamp_invalid, a timestamp given did not verify; signature_invalid, the signature did not verify; signature_too_large, the signature did not fit in the file; document_altered, the sealed file did not begin with the file sealed; document_unreadable, the document is not a readable PDF; document_missing, the stored document is missing or is not the one recorded; storage_unavailable, the document store did not answer; ledger_unverified, the envelope's record did not verify; fields_mismatch, a field's value is not the one the record holds; final_document_invalid, the final document cannot be drawn. Once it is completed, sealed_copy holds the size, the SHA-256 and the time of its sealed copy, and is null before.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public XipHub.XipSign.Sdk.Client.ApiResponse<Envelope> GetEnvelopeWithHttpInfo(string id)
        {
            // An id whose segment is empty, "." or ".." would ask another route: System.Uri removes a dot segment.
            XipHub.XipSign.Sdk.PathSegments.Check(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id), "GetEnvelope");

            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("id", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id)); // path parameter


            // make the HTTP request
            var localVarResponse = this.Client.Get<Envelope>("/envelopes/{id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetEnvelope", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Retrieve an envelope
        /// </summary>
        /// <remarks>
        /// Reads an envelope of the key's org and environment. Any other envelope answers not_found. An envelope every signer has signed and every approver has approved is signed until its seal is made, and completed after; with a signer or an approver still to act it is sent. A recipient's status can end handed_off, where a signer or an approver passed their turn to another person: handed_off_to names that person, who is a recipient of their own with the same order, so two recipients can share one order, and an envelope can hold more recipients than the request that made it named. While it is signed, seal_failure holds the code and the time of the last try that did not finish, and is null before one fails and once it is completed; XipSign tries again. The codes: credential_unconfigured, no signing key is set for the environment of the envelope; signer_unavailable, the signing key did not answer; signer_certificate_invalid, the signing certificate cannot be used; timestamp_missing, no timestamp was given; timestamp_invalid, a timestamp given did not verify; signature_invalid, the signature did not verify; signature_too_large, the signature did not fit in the file; document_altered, the sealed file did not begin with the file sealed; document_unreadable, the document is not a readable PDF; document_missing, the stored document is missing or is not the one recorded; storage_unavailable, the document store did not answer; ledger_unverified, the envelope's record did not verify; fields_mismatch, a field's value is not the one the record holds; final_document_invalid, the final document cannot be drawn. Once it is completed, sealed_copy holds the size, the SHA-256 and the time of its sealed copy, and is null before.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public async System.Threading.Tasks.Task<Envelope> GetEnvelopeAsync(string id, System.Threading.CancellationToken cancellationToken = default)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<Envelope> localVarResponse = await GetEnvelopeWithHttpInfoAsync(id, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Retrieve an envelope
        /// </summary>
        /// <remarks>
        /// Reads an envelope of the key's org and environment. Any other envelope answers not_found. An envelope every signer has signed and every approver has approved is signed until its seal is made, and completed after; with a signer or an approver still to act it is sent. A recipient's status can end handed_off, where a signer or an approver passed their turn to another person: handed_off_to names that person, who is a recipient of their own with the same order, so two recipients can share one order, and an envelope can hold more recipients than the request that made it named. While it is signed, seal_failure holds the code and the time of the last try that did not finish, and is null before one fails and once it is completed; XipSign tries again. The codes: credential_unconfigured, no signing key is set for the environment of the envelope; signer_unavailable, the signing key did not answer; signer_certificate_invalid, the signing certificate cannot be used; timestamp_missing, no timestamp was given; timestamp_invalid, a timestamp given did not verify; signature_invalid, the signature did not verify; signature_too_large, the signature did not fit in the file; document_altered, the sealed file did not begin with the file sealed; document_unreadable, the document is not a readable PDF; document_missing, the stored document is missing or is not the one recorded; storage_unavailable, the document store did not answer; ledger_unverified, the envelope's record did not verify; fields_mismatch, a field's value is not the one the record holds; final_document_invalid, the final document cannot be drawn. Once it is completed, sealed_copy holds the size, the SHA-256 and the time of its sealed copy, and is null before.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public async System.Threading.Tasks.Task<XipHub.XipSign.Sdk.Client.ApiResponse<Envelope>> GetEnvelopeWithHttpInfoAsync(string id, System.Threading.CancellationToken cancellationToken = default)
        {
            // An id whose segment is empty, "." or ".." would ask another route: System.Uri removes a dot segment.
            XipHub.XipSign.Sdk.PathSegments.Check(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id), "GetEnvelope");


            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("id", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id)); // path parameter


            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<Envelope>("/envelopes/{id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetEnvelope", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Retrieve an envelope's sealed copy
        /// </summary>
        /// <remarks>
        /// Answers a link to download the sealed copy of a completed envelope of the key's org and environment, with its size_bytes and sha256, which the downloaded file is checked against. The file is one PDF: the signed document, then the pages of any file a signer attached, then its certificate of completion as its last pages. The link is good until expires_at and stops at once if the key is revoked. An envelope that is not completed answers conflict, and any other answers not_found.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public SealedCopyDownload GetSealedCopy(string id)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<SealedCopyDownload> localVarResponse = GetSealedCopyWithHttpInfo(id);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Retrieve an envelope's sealed copy
        /// </summary>
        /// <remarks>
        /// Answers a link to download the sealed copy of a completed envelope of the key's org and environment, with its size_bytes and sha256, which the downloaded file is checked against. The file is one PDF: the signed document, then the pages of any file a signer attached, then its certificate of completion as its last pages. The link is good until expires_at and stops at once if the key is revoked. An envelope that is not completed answers conflict, and any other answers not_found.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public XipHub.XipSign.Sdk.Client.ApiResponse<SealedCopyDownload> GetSealedCopyWithHttpInfo(string id)
        {
            // An id whose segment is empty, "." or ".." would ask another route: System.Uri removes a dot segment.
            XipHub.XipSign.Sdk.PathSegments.Check(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id), "GetSealedCopy");

            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("id", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id)); // path parameter


            // make the HTTP request
            var localVarResponse = this.Client.Get<SealedCopyDownload>("/envelopes/{id}/sealed-copy", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetSealedCopy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Retrieve an envelope's sealed copy
        /// </summary>
        /// <remarks>
        /// Answers a link to download the sealed copy of a completed envelope of the key's org and environment, with its size_bytes and sha256, which the downloaded file is checked against. The file is one PDF: the signed document, then the pages of any file a signer attached, then its certificate of completion as its last pages. The link is good until expires_at and stops at once if the key is revoked. An envelope that is not completed answers conflict, and any other answers not_found.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public async System.Threading.Tasks.Task<SealedCopyDownload> GetSealedCopyAsync(string id, System.Threading.CancellationToken cancellationToken = default)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<SealedCopyDownload> localVarResponse = await GetSealedCopyWithHttpInfoAsync(id, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Retrieve an envelope's sealed copy
        /// </summary>
        /// <remarks>
        /// Answers a link to download the sealed copy of a completed envelope of the key's org and environment, with its size_bytes and sha256, which the downloaded file is checked against. The file is one PDF: the signed document, then the pages of any file a signer attached, then its certificate of completion as its last pages. The link is good until expires_at and stops at once if the key is revoked. An envelope that is not completed answers conflict, and any other answers not_found.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public async System.Threading.Tasks.Task<XipHub.XipSign.Sdk.Client.ApiResponse<SealedCopyDownload>> GetSealedCopyWithHttpInfoAsync(string id, System.Threading.CancellationToken cancellationToken = default)
        {
            // An id whose segment is empty, "." or ".." would ask another route: System.Uri removes a dot segment.
            XipHub.XipSign.Sdk.PathSegments.Check(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id), "GetSealedCopy");


            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("id", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id)); // path parameter


            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<SealedCopyDownload>("/envelopes/{id}/sealed-copy", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetSealedCopy", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Retrieve an envelope waiting on the person
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key, and answers only while the app holds a signing limit the person approved: without one, 403 signing_limit_required. The envelopes are those sent to the address the person proved when they approved the limit, from any sender, that are open and wait on the person's signature now. An envelope whose org asks for an emailed code is not among them. Reads one with its documents and the fields the person fills; any other envelope answers not_found. Its filled member holds what the sender and the signers who have signed already filled in on the documents, a signature or initials given as the signer's name and a hash, and an attached file by its name alone. The linked files do not show these, so show them to the person before they sign; the envelope's ledger records them as shown through the app. A field the sender tied to a checkbox of the person's with shown_when, whose field_id is the checkbox's field ID, shows only while that checkbox is checked where checked is true, or is not checked where checked is false: a field that does not show takes no entry. Each document has a link on the files host, and reading its bytes through the link is recorded in the envelope's ledger as a view made through the app, naming the app and the limit.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public SigningRequest GetSigningRequest(string id)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<SigningRequest> localVarResponse = GetSigningRequestWithHttpInfo(id);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Retrieve an envelope waiting on the person
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key, and answers only while the app holds a signing limit the person approved: without one, 403 signing_limit_required. The envelopes are those sent to the address the person proved when they approved the limit, from any sender, that are open and wait on the person's signature now. An envelope whose org asks for an emailed code is not among them. Reads one with its documents and the fields the person fills; any other envelope answers not_found. Its filled member holds what the sender and the signers who have signed already filled in on the documents, a signature or initials given as the signer's name and a hash, and an attached file by its name alone. The linked files do not show these, so show them to the person before they sign; the envelope's ledger records them as shown through the app. A field the sender tied to a checkbox of the person's with shown_when, whose field_id is the checkbox's field ID, shows only while that checkbox is checked where checked is true, or is not checked where checked is false: a field that does not show takes no entry. Each document has a link on the files host, and reading its bytes through the link is recorded in the envelope's ledger as a view made through the app, naming the app and the limit.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public XipHub.XipSign.Sdk.Client.ApiResponse<SigningRequest> GetSigningRequestWithHttpInfo(string id)
        {
            // An id whose segment is empty, "." or ".." would ask another route: System.Uri removes a dot segment.
            XipHub.XipSign.Sdk.PathSegments.Check(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id), "GetSigningRequest");

            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("id", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id)); // path parameter


            // make the HTTP request
            var localVarResponse = this.Client.Get<SigningRequest>("/signing-requests/{id}", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetSigningRequest", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Retrieve an envelope waiting on the person
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key, and answers only while the app holds a signing limit the person approved: without one, 403 signing_limit_required. The envelopes are those sent to the address the person proved when they approved the limit, from any sender, that are open and wait on the person's signature now. An envelope whose org asks for an emailed code is not among them. Reads one with its documents and the fields the person fills; any other envelope answers not_found. Its filled member holds what the sender and the signers who have signed already filled in on the documents, a signature or initials given as the signer's name and a hash, and an attached file by its name alone. The linked files do not show these, so show them to the person before they sign; the envelope's ledger records them as shown through the app. A field the sender tied to a checkbox of the person's with shown_when, whose field_id is the checkbox's field ID, shows only while that checkbox is checked where checked is true, or is not checked where checked is false: a field that does not show takes no entry. Each document has a link on the files host, and reading its bytes through the link is recorded in the envelope's ledger as a view made through the app, naming the app and the limit.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public async System.Threading.Tasks.Task<SigningRequest> GetSigningRequestAsync(string id, System.Threading.CancellationToken cancellationToken = default)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<SigningRequest> localVarResponse = await GetSigningRequestWithHttpInfoAsync(id, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Retrieve an envelope waiting on the person
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key, and answers only while the app holds a signing limit the person approved: without one, 403 signing_limit_required. The envelopes are those sent to the address the person proved when they approved the limit, from any sender, that are open and wait on the person's signature now. An envelope whose org asks for an emailed code is not among them. Reads one with its documents and the fields the person fills; any other envelope answers not_found. Its filled member holds what the sender and the signers who have signed already filled in on the documents, a signature or initials given as the signer's name and a hash, and an attached file by its name alone. The linked files do not show these, so show them to the person before they sign; the envelope's ledger records them as shown through the app. A field the sender tied to a checkbox of the person's with shown_when, whose field_id is the checkbox's field ID, shows only while that checkbox is checked where checked is true, or is not checked where checked is false: a field that does not show takes no entry. Each document has a link on the files host, and reading its bytes through the link is recorded in the envelope's ledger as a view made through the app, naming the app and the limit.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public async System.Threading.Tasks.Task<XipHub.XipSign.Sdk.Client.ApiResponse<SigningRequest>> GetSigningRequestWithHttpInfoAsync(string id, System.Threading.CancellationToken cancellationToken = default)
        {
            // An id whose segment is empty, "." or ".." would ask another route: System.Uri removes a dot segment.
            XipHub.XipSign.Sdk.PathSegments.Check(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id), "GetSigningRequest");


            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("id", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id)); // path parameter


            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<SigningRequest>("/signing-requests/{id}", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("GetSigningRequest", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// List envelopes
        /// </summary>
        /// <remarks>
        /// Lists the envelopes of the key's org and environment. Newest first, 20 a page where limit is not sent. starting_after takes a page's next_cursor and ending_before its previous_cursor, with the same state and search.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public EnvelopePage ListEnvelopes(string state = default, string startingAfter = default, string endingBefore = default, int? limit = default)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<EnvelopePage> localVarResponse = ListEnvelopesWithHttpInfo(state, startingAfter, endingBefore, limit);
            return localVarResponse.Data;
        }

        /// <summary>
        /// List envelopes
        /// </summary>
        /// <remarks>
        /// Lists the envelopes of the key's org and environment. Newest first, 20 a page where limit is not sent. starting_after takes a page's next_cursor and ending_before its previous_cursor, with the same state and search.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public XipHub.XipSign.Sdk.Client.ApiResponse<EnvelopePage> ListEnvelopesWithHttpInfo(string state = default, string startingAfter = default, string endingBefore = default, int? limit = default)
        {
            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            if (state != null)
            {
                localVarRequestOptions.QueryParameters.Add(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToMultiMap("", "state", state));
            }
            if (startingAfter != null)
            {
                localVarRequestOptions.QueryParameters.Add(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToMultiMap("", "starting_after", startingAfter));
            }
            if (endingBefore != null)
            {
                localVarRequestOptions.QueryParameters.Add(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToMultiMap("", "ending_before", endingBefore));
            }
            if (limit != null)
            {
                localVarRequestOptions.QueryParameters.Add(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToMultiMap("", "limit", limit));
            }


            // make the HTTP request
            var localVarResponse = this.Client.Get<EnvelopePage>("/envelopes", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ListEnvelopes", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// List envelopes
        /// </summary>
        /// <remarks>
        /// Lists the envelopes of the key's org and environment. Newest first, 20 a page where limit is not sent. starting_after takes a page's next_cursor and ending_before its previous_cursor, with the same state and search.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public async System.Threading.Tasks.Task<EnvelopePage> ListEnvelopesAsync(string state = default, string startingAfter = default, string endingBefore = default, int? limit = default, System.Threading.CancellationToken cancellationToken = default)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<EnvelopePage> localVarResponse = await ListEnvelopesWithHttpInfoAsync(state, startingAfter, endingBefore, limit, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// List envelopes
        /// </summary>
        /// <remarks>
        /// Lists the envelopes of the key's org and environment. Newest first, 20 a page where limit is not sent. starting_after takes a page's next_cursor and ending_before its previous_cursor, with the same state and search.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public async System.Threading.Tasks.Task<XipHub.XipSign.Sdk.Client.ApiResponse<EnvelopePage>> ListEnvelopesWithHttpInfoAsync(string state = default, string startingAfter = default, string endingBefore = default, int? limit = default, System.Threading.CancellationToken cancellationToken = default)
        {

            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            if (state != null)
            {
                localVarRequestOptions.QueryParameters.Add(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToMultiMap("", "state", state));
            }
            if (startingAfter != null)
            {
                localVarRequestOptions.QueryParameters.Add(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToMultiMap("", "starting_after", startingAfter));
            }
            if (endingBefore != null)
            {
                localVarRequestOptions.QueryParameters.Add(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToMultiMap("", "ending_before", endingBefore));
            }
            if (limit != null)
            {
                localVarRequestOptions.QueryParameters.Add(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToMultiMap("", "limit", limit));
            }


            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<EnvelopePage>("/envelopes", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ListEnvelopes", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// List the envelopes waiting on the person
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key, and answers only while the app holds a signing limit the person approved: without one, 403 signing_limit_required. The envelopes are those sent to the address the person proved when they approved the limit, from any sender, that are open and wait on the person's signature now. An envelope whose org asks for an emailed code is not among them.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public SigningRequestPage ListSigningRequests(string startingAfter = default, string endingBefore = default, int? limit = default)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<SigningRequestPage> localVarResponse = ListSigningRequestsWithHttpInfo(startingAfter, endingBefore, limit);
            return localVarResponse.Data;
        }

        /// <summary>
        /// List the envelopes waiting on the person
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key, and answers only while the app holds a signing limit the person approved: without one, 403 signing_limit_required. The envelopes are those sent to the address the person proved when they approved the limit, from any sender, that are open and wait on the person's signature now. An envelope whose org asks for an emailed code is not among them.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public XipHub.XipSign.Sdk.Client.ApiResponse<SigningRequestPage> ListSigningRequestsWithHttpInfo(string startingAfter = default, string endingBefore = default, int? limit = default)
        {
            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            if (startingAfter != null)
            {
                localVarRequestOptions.QueryParameters.Add(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToMultiMap("", "starting_after", startingAfter));
            }
            if (endingBefore != null)
            {
                localVarRequestOptions.QueryParameters.Add(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToMultiMap("", "ending_before", endingBefore));
            }
            if (limit != null)
            {
                localVarRequestOptions.QueryParameters.Add(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToMultiMap("", "limit", limit));
            }


            // make the HTTP request
            var localVarResponse = this.Client.Get<SigningRequestPage>("/signing-requests", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ListSigningRequests", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// List the envelopes waiting on the person
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key, and answers only while the app holds a signing limit the person approved: without one, 403 signing_limit_required. The envelopes are those sent to the address the person proved when they approved the limit, from any sender, that are open and wait on the person's signature now. An envelope whose org asks for an emailed code is not among them.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public async System.Threading.Tasks.Task<SigningRequestPage> ListSigningRequestsAsync(string startingAfter = default, string endingBefore = default, int? limit = default, System.Threading.CancellationToken cancellationToken = default)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<SigningRequestPage> localVarResponse = await ListSigningRequestsWithHttpInfoAsync(startingAfter, endingBefore, limit, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// List the envelopes waiting on the person
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key, and answers only while the app holds a signing limit the person approved: without one, 403 signing_limit_required. The envelopes are those sent to the address the person proved when they approved the limit, from any sender, that are open and wait on the person's signature now. An envelope whose org asks for an emailed code is not among them.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public async System.Threading.Tasks.Task<XipHub.XipSign.Sdk.Client.ApiResponse<SigningRequestPage>> ListSigningRequestsWithHttpInfoAsync(string startingAfter = default, string endingBefore = default, int? limit = default, System.Threading.CancellationToken cancellationToken = default)
        {

            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            if (startingAfter != null)
            {
                localVarRequestOptions.QueryParameters.Add(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToMultiMap("", "starting_after", startingAfter));
            }
            if (endingBefore != null)
            {
                localVarRequestOptions.QueryParameters.Add(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToMultiMap("", "ending_before", endingBefore));
            }
            if (limit != null)
            {
                localVarRequestOptions.QueryParameters.Add(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToMultiMap("", "limit", limit));
            }


            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.GetAsync<SigningRequestPage>("/signing-requests", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ListSigningRequests", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search envelopes
        /// </summary>
        /// <remarks>
        /// Finds the envelopes of the key's org and environment whose title, or a recipient's name or email address, holds q, in any case. Newest first, 20 a page where limit is not sent. starting_after takes a page's next_cursor and ending_before its previous_cursor, with the same state and search.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public EnvelopePage SearchEnvelopes(SearchEnvelopes searchEnvelopes)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<EnvelopePage> localVarResponse = SearchEnvelopesWithHttpInfo(searchEnvelopes);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search envelopes
        /// </summary>
        /// <remarks>
        /// Finds the envelopes of the key's org and environment whose title, or a recipient's name or email address, holds q, in any case. Newest first, 20 a page where limit is not sent. starting_after takes a page's next_cursor and ending_before its previous_cursor, with the same state and search.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public XipHub.XipSign.Sdk.Client.ApiResponse<EnvelopePage> SearchEnvelopesWithHttpInfo(SearchEnvelopes searchEnvelopes)
        {
            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = searchEnvelopes;


            // make the HTTP request
            var localVarResponse = this.Client.Post<EnvelopePage>("/envelopes/search", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchEnvelopes", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Search envelopes
        /// </summary>
        /// <remarks>
        /// Finds the envelopes of the key's org and environment whose title, or a recipient's name or email address, holds q, in any case. Newest first, 20 a page where limit is not sent. starting_after takes a page's next_cursor and ending_before its previous_cursor, with the same state and search.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public async System.Threading.Tasks.Task<EnvelopePage> SearchEnvelopesAsync(SearchEnvelopes searchEnvelopes, System.Threading.CancellationToken cancellationToken = default)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<EnvelopePage> localVarResponse = await SearchEnvelopesWithHttpInfoAsync(searchEnvelopes, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Search envelopes
        /// </summary>
        /// <remarks>
        /// Finds the envelopes of the key's org and environment whose title, or a recipient's name or email address, holds q, in any case. Newest first, 20 a page where limit is not sent. starting_after takes a page's next_cursor and ending_before its previous_cursor, with the same state and search.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        public async System.Threading.Tasks.Task<XipHub.XipSign.Sdk.Client.ApiResponse<EnvelopePage>> SearchEnvelopesWithHttpInfoAsync(SearchEnvelopes searchEnvelopes, System.Threading.CancellationToken cancellationToken = default)
        {

            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.Data = searchEnvelopes;


            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<EnvelopePage>("/envelopes/search", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchEnvelopes", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Sign the envelope as the person
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key, and answers only while the app holds a signing limit the person approved: without one, 403 signing_limit_required. The envelopes are those sent to the address the person proved when they approved the limit, from any sender, that are open and wait on the person's signature now. An envelope whose org asks for an emailed code is not among them. Signs the person's turn on one: XipSign types the name the sender gave the recipient as the signature, and as the initials where the envelope has an initials field, so no mark is sent. Exactly one of instruction and reference is required: the text of what the person told the app, or the app's own reference to it, which the record keeps with the app and the limit. An envelope that is not the person's to sign now answers not_found, a name the typed signature cannot draw answers mark_invalid, a field the person must fill and the request leaves empty answers field_value_required, and an entry that does not fit its field answers field_entry_invalid, each recording nothing. A field the sender tied to a checkbox of the person's with shown_when, whose field_id is the checkbox's field ID, shows only while that checkbox is checked where checked is true, or is not checked where checked is false: a field that does not show needs no value, and an entry for one answers field_entry_invalid. A field of kind attachment takes its file on XipSign's page alone, so a turn where one shows is signed there: the request answers field_value_required, recording nothing. A request sent again within 24 hours with the same Idempotency-Key is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        public Signed SignSigningRequest(string id, string idempotencyKey, SignSigningRequest signSigningRequest)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<Signed> localVarResponse = SignSigningRequestWithHttpInfo(id, idempotencyKey, signSigningRequest);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Sign the envelope as the person
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key, and answers only while the app holds a signing limit the person approved: without one, 403 signing_limit_required. The envelopes are those sent to the address the person proved when they approved the limit, from any sender, that are open and wait on the person's signature now. An envelope whose org asks for an emailed code is not among them. Signs the person's turn on one: XipSign types the name the sender gave the recipient as the signature, and as the initials where the envelope has an initials field, so no mark is sent. Exactly one of instruction and reference is required: the text of what the person told the app, or the app's own reference to it, which the record keeps with the app and the limit. An envelope that is not the person's to sign now answers not_found, a name the typed signature cannot draw answers mark_invalid, a field the person must fill and the request leaves empty answers field_value_required, and an entry that does not fit its field answers field_entry_invalid, each recording nothing. A field the sender tied to a checkbox of the person's with shown_when, whose field_id is the checkbox's field ID, shows only while that checkbox is checked where checked is true, or is not checked where checked is false: a field that does not show needs no value, and an entry for one answers field_entry_invalid. A field of kind attachment takes its file on XipSign's page alone, so a turn where one shows is signed there: the request answers field_value_required, recording nothing. A request sent again within 24 hours with the same Idempotency-Key is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        public XipHub.XipSign.Sdk.Client.ApiResponse<Signed> SignSigningRequestWithHttpInfo(string id, string idempotencyKey, SignSigningRequest signSigningRequest)
        {
            // An id whose segment is empty, "." or ".." would ask another route: System.Uri removes a dot segment.
            XipHub.XipSign.Sdk.PathSegments.Check(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id), "SignSigningRequest");

            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("id", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.HeaderParameters.Add("Idempotency-Key", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(idempotencyKey)); // header parameter
            localVarRequestOptions.Data = signSigningRequest;


            // make the HTTP request
            var localVarResponse = this.Client.Post<Signed>("/signing-requests/{id}/sign", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SignSigningRequest", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Sign the envelope as the person
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key, and answers only while the app holds a signing limit the person approved: without one, 403 signing_limit_required. The envelopes are those sent to the address the person proved when they approved the limit, from any sender, that are open and wait on the person's signature now. An envelope whose org asks for an emailed code is not among them. Signs the person's turn on one: XipSign types the name the sender gave the recipient as the signature, and as the initials where the envelope has an initials field, so no mark is sent. Exactly one of instruction and reference is required: the text of what the person told the app, or the app's own reference to it, which the record keeps with the app and the limit. An envelope that is not the person's to sign now answers not_found, a name the typed signature cannot draw answers mark_invalid, a field the person must fill and the request leaves empty answers field_value_required, and an entry that does not fit its field answers field_entry_invalid, each recording nothing. A field the sender tied to a checkbox of the person's with shown_when, whose field_id is the checkbox's field ID, shows only while that checkbox is checked where checked is true, or is not checked where checked is false: a field that does not show needs no value, and an entry for one answers field_entry_invalid. A field of kind attachment takes its file on XipSign's page alone, so a turn where one shows is signed there: the request answers field_value_required, recording nothing. A request sent again within 24 hours with the same Idempotency-Key is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        public async System.Threading.Tasks.Task<Signed> SignSigningRequestAsync(string id, string idempotencyKey, SignSigningRequest signSigningRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<Signed> localVarResponse = await SignSigningRequestWithHttpInfoAsync(id, idempotencyKey, signSigningRequest, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Sign the envelope as the person
        /// </summary>
        /// <remarks>
        /// Takes the access token of an app a person connected, never an API key, and answers only while the app holds a signing limit the person approved: without one, 403 signing_limit_required. The envelopes are those sent to the address the person proved when they approved the limit, from any sender, that are open and wait on the person's signature now. An envelope whose org asks for an emailed code is not among them. Signs the person's turn on one: XipSign types the name the sender gave the recipient as the signature, and as the initials where the envelope has an initials field, so no mark is sent. Exactly one of instruction and reference is required: the text of what the person told the app, or the app's own reference to it, which the record keeps with the app and the limit. An envelope that is not the person's to sign now answers not_found, a name the typed signature cannot draw answers mark_invalid, a field the person must fill and the request leaves empty answers field_value_required, and an entry that does not fit its field answers field_entry_invalid, each recording nothing. A field the sender tied to a checkbox of the person's with shown_when, whose field_id is the checkbox's field ID, shows only while that checkbox is checked where checked is true, or is not checked where checked is false: a field that does not show needs no value, and an entry for one answers field_entry_invalid. A field of kind attachment takes its file on XipSign's page alone, so a turn where one shows is signed there: the request answers field_value_required, recording nothing. A request sent again within 24 hours with the same Idempotency-Key is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        public async System.Threading.Tasks.Task<XipHub.XipSign.Sdk.Client.ApiResponse<Signed>> SignSigningRequestWithHttpInfoAsync(string id, string idempotencyKey, SignSigningRequest signSigningRequest, System.Threading.CancellationToken cancellationToken = default)
        {
            // An id whose segment is empty, "." or ".." would ask another route: System.Uri removes a dot segment.
            XipHub.XipSign.Sdk.PathSegments.Check(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id), "SignSigningRequest");


            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("id", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.HeaderParameters.Add("Idempotency-Key", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(idempotencyKey)); // header parameter
            localVarRequestOptions.Data = signSigningRequest;


            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<Signed>("/signing-requests/{id}/sign", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SignSigningRequest", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Void an envelope
        /// </summary>
        /// <remarks>
        /// A request sent again within 24 hours with the same Idempotency-Key is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        public EnvelopeVoided VoidEnvelope(string id, string idempotencyKey)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<EnvelopeVoided> localVarResponse = VoidEnvelopeWithHttpInfo(id, idempotencyKey);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Void an envelope
        /// </summary>
        /// <remarks>
        /// A request sent again within 24 hours with the same Idempotency-Key is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        public XipHub.XipSign.Sdk.Client.ApiResponse<EnvelopeVoided> VoidEnvelopeWithHttpInfo(string id, string idempotencyKey)
        {
            // An id whose segment is empty, "." or ".." would ask another route: System.Uri removes a dot segment.
            XipHub.XipSign.Sdk.PathSegments.Check(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id), "VoidEnvelope");

            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };

            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("id", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.HeaderParameters.Add("Idempotency-Key", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(idempotencyKey)); // header parameter


            // make the HTTP request
            var localVarResponse = this.Client.Post<EnvelopeVoided>("/envelopes/{id}/void", localVarRequestOptions, this.Configuration);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("VoidEnvelope", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Void an envelope
        /// </summary>
        /// <remarks>
        /// A request sent again within 24 hours with the same Idempotency-Key is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        public async System.Threading.Tasks.Task<EnvelopeVoided> VoidEnvelopeAsync(string id, string idempotencyKey, System.Threading.CancellationToken cancellationToken = default)
        {
            XipHub.XipSign.Sdk.Client.ApiResponse<EnvelopeVoided> localVarResponse = await VoidEnvelopeWithHttpInfoAsync(id, idempotencyKey, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Void an envelope
        /// </summary>
        /// <remarks>
        /// A request sent again within 24 hours with the same Idempotency-Key is answered with the first response and its X-Request-Id.
        /// </remarks>
        /// <exception cref="XipHub.XipSign.Sdk.Client.ApiException">Thrown where the API refuses the call, or its answer can't be read.</exception>
        /// <param name="idempotencyKey">A key you make for this request, at most 255 characters.</param>
        public async System.Threading.Tasks.Task<XipHub.XipSign.Sdk.Client.ApiResponse<EnvelopeVoided>> VoidEnvelopeWithHttpInfoAsync(string id, string idempotencyKey, System.Threading.CancellationToken cancellationToken = default)
        {
            // An id whose segment is empty, "." or ".." would ask another route: System.Uri removes a dot segment.
            XipHub.XipSign.Sdk.PathSegments.Check(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id), "VoidEnvelope");


            XipHub.XipSign.Sdk.Client.RequestOptions localVarRequestOptions = new XipHub.XipSign.Sdk.Client.RequestOptions();

            string[] _contentTypes = new string[] {
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json"
            };


            var localVarContentType = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = XipHub.XipSign.Sdk.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            localVarRequestOptions.PathParameters.Add("id", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id)); // path parameter
            localVarRequestOptions.HeaderParameters.Add("Idempotency-Key", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(idempotencyKey)); // header parameter


            // make the HTTP request

            var localVarResponse = await this.AsynchronousClient.PostAsync<EnvelopeVoided>("/envelopes/{id}/void", localVarRequestOptions, this.Configuration, cancellationToken).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("VoidEnvelope", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

    }
}
