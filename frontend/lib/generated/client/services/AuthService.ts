/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { UserDto } from '../models/UserDto';
import type { CancelablePromise } from '../core/CancelablePromise';
import { OpenAPI } from '../core/OpenAPI';
import { request as __request } from '../core/request';
export class AuthService {
    /**
     * @param returnUrl
     * @returns any Success
     * @throws ApiError
     */
    public static getApiAuthGoogle(
        returnUrl?: string,
    ): CancelablePromise<any> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/Auth/google',
            query: {
                'returnUrl': returnUrl,
            },
        });
    }
    /**
     * @param returnUrl
     * @returns any Success
     * @throws ApiError
     */
    public static getApiAuthGithub(
        returnUrl?: string,
    ): CancelablePromise<any> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/Auth/github',
            query: {
                'returnUrl': returnUrl,
            },
        });
    }
    /**
     * @param returnUrl
     * @returns any Success
     * @throws ApiError
     */
    public static getApiAuthGoogleCallback(
        returnUrl?: string,
    ): CancelablePromise<any> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/Auth/google/callback',
            query: {
                'returnUrl': returnUrl,
            },
        });
    }
    /**
     * @param returnUrl
     * @returns any Success
     * @throws ApiError
     */
    public static getApiAuthGithubCallback(
        returnUrl?: string,
    ): CancelablePromise<any> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/Auth/github/callback',
            query: {
                'returnUrl': returnUrl,
            },
        });
    }
    /**
     * @returns UserDto Success
     * @throws ApiError
     */
    public static getApiAuthMe(): CancelablePromise<UserDto> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/Auth/me',
            errors: {
                401: `Unauthorized`,
            },
        });
    }
    /**
     * @returns any Success
     * @throws ApiError
     */
    public static postApiAuthLogout(): CancelablePromise<any> {
        return __request(OpenAPI, {
            method: 'POST',
            url: '/api/Auth/logout',
        });
    }
}
